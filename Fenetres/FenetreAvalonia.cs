using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using GalacticShrine.Apparence.Avalonia.Convertisseurs;
using GalacticShrine.Apparence.Styles;
using GalacticShrine.Apparence.Avalonia.Themes;
using GalacticShrine.Apparence.Rendu.Avalonia;
using GalacticShrine.Configuration;
using GalacticShrine.Enumerations.Apparence;

namespace GalacticShrine.Apparence.Fenetres {

	/// <summary>
	/// [EN] An Avalonia window using portable GSEVS window and title styles.
	/// [FR] Fenêtre Avalonia utilisant les styles GSEVS portables de fenêtre et de titre.
	/// </summary>
	public sealed class FenetreAvalonia : Window {

		private const int AttributRenduHorsClientDwm = 2; // DWMWA_NCRENDERING_POLICY
		private const uint RenduHorsClientDesactiveDwm = 1; // DWMNCRP_DISABLED

		/** <inheritdoc cref="ImageIconeTitre"/> **/
		public static readonly StyledProperty<IImage?> ImageIconeTitreProperty =
			AvaloniaProperty.Register<FenetreAvalonia, IImage?>(nameof(ImageIconeTitre));

		private static readonly ControlTheme _ThemeBoutonGsP = new(typeof(Button)) {
			Setters = {
				new Setter(TemplateProperty, new FuncControlTemplate<Button>((_, Portee) => new ContentPresenter {
					Name = "PART_ContentPresenter",
					Background = Brushes.Transparent,
					Padding = new Thickness(1, 0),
					HorizontalContentAlignment = HorizontalAlignment.Center,
					VerticalContentAlignment = VerticalAlignment.Center,
					[~ContentPresenter.ContentProperty] = new TemplateBinding(ContentControl.ContentProperty)
				}.RegisterInNameScope(Portee)))
			}
		};

		private readonly TextBlock _Titre = new();
		private readonly Image _IconeTitre = new() { Name = "GsIconeTitre", IsHitTestVisible = false };
		private readonly OptionsApparence _Options;
		private ThemeGsPAvalonia? _Theme;
		private Border? _Grip;
		private Action? _ActualiserSprites;
		private readonly CoinsArrondisGsP _CoinsNormaux;
		private Bitmap? _IconeFenetreDecodee;
		private CadreDecoreLinux? _CadreDecoreLinux;

		/** <inheritdoc cref="AfficherOmbreArrondieLinux"/> **/
		public static readonly StyledProperty<bool> AfficherOmbreArrondieLinuxProperty =
			AvaloniaProperty.Register<FenetreAvalonia, bool>(nameof(AfficherOmbreArrondieLinux));

		/**
		 * <summary>
		 *   [EN] Enables the soft rounded GsP window shadow on Linux/X11. Off by default.
		 *   [FR] Active l’ombre douce du cadre GsP sur Linux/X11. Désactivée par défaut.
		 * </summary>
		 **/
		public bool AfficherOmbreArrondieLinux {
			get => GetValue(AfficherOmbreArrondieLinuxProperty);
			set => SetValue(AfficherOmbreArrondieLinuxProperty, value);
		}

		public FenetreAvalonia(
			StyleFenetre Style, Control Contenu, OptionsApparence? Options = null,
			Control? ContenuEtat = null, StyleFond? FondEtat = null, ThemeGsPAvalonia? Theme = null)
			: this(Style, Contenu, Options, ContenuEtat, FondEtat, Theme, null) { }

		/**
		 * <summary>
		 *   [EN] Creates a window with an explicit choice of rounded GsP corners for the normal state.
		 *   [FR] Crée une fenêtre avec un choix explicite de coins GsP arrondis en mode normal.
		 * </summary>
		 * <param name="Style">[EN] Portable window style.
		 *                     [FR] Style portable de la fenêtre.</param>
		 * <param name="Contenu">[EN] Main content.
		 *                       [FR] Contenu principal.</param>
		 * <param name="Coins">[EN] Corners to display as rounded in normal mode.
		 *                     [FR] Coins à afficher arrondis en mode normal.</param>
		 * <param name="Theme">[EN] Loaded GsP theme.
		 *                     [FR] Thème GsP chargé.</param>
		 * <param name="Options">[EN] Optional shared appearance options.
		 *                       [FR] Options communes d’apparence facultatives.</param>
		 * <param name="ContenuEtat">[EN] Optional status bar content.
		 *                           [FR] Contenu facultatif de la barre d’état.</param>
		 * <param name="FondEtat">[EN] Optional status bar background.
		 *                        [FR] Fond facultatif de la barre d’état.</param>
		 **/
		public FenetreAvalonia(StyleFenetre Style, Control Contenu, CoinsArrondisGsP Coins, ThemeGsPAvalonia Theme,
			OptionsApparence? Options = null, Control? ContenuEtat = null, StyleFond? FondEtat = null)
			: this(Style, Contenu, Options, ContenuEtat, FondEtat, Theme ?? throw new ArgumentNullException(nameof(Theme)), Coins) { }

		private FenetreAvalonia(StyleFenetre Style, Control Contenu, OptionsApparence? Options, Control? ContenuEtat,
			StyleFond? FondEtat, ThemeGsPAvalonia? Theme, CoinsArrondisGsP? Coins) {
			ArgumentNullException.ThrowIfNull(Style);
			ArgumentNullException.ThrowIfNull(Contenu);
			_Options = Options ?? new OptionsApparence();
			_Theme = Theme;
			_CoinsNormaux = (Coins ?? (_Options.CoinsArrondis ? CoinsArrondisGsP.Tous : CoinsArrondisGsP.Aucun)) & CoinsArrondisGsP.Tous;
			Title = Style.Nom;
			WindowDecorations = WindowDecorations.BorderOnly;
			if(Theme is not null && _CoinsNormaux != CoinsArrondisGsP.Aucun) {
				ConfigurerCadreArrondi();
			}
			MinWidth = 280;
			MinHeight = 120;

			Grid Zones = new() { RowDefinitions = new RowDefinitions("Auto,*,Auto") };
			Border? Titre = _Options.AfficherBarreTitre ? CreerBarreTitre(Style) : null;
			if(Theme is null && Titre is not null) { Zones.Children.Add(Titre); }
			Grid.SetRow(Contenu, 1);
			Zones.Children.Add(Contenu);
			if(ContenuEtat is not null) {
				Border BarreEtat = new() {
					Name = "GsBarreEtat",
					Background = ConvertisseurStyleAvalonia.VersPinceau(FondEtat ?? StyleFond.Transparent()),
					Padding = new Thickness(12, 6),
					Child = ContenuEtat
				};
				Grid.SetRow(BarreEtat, 2);
				Zones.Children.Add(BarreEtat);
			}

			Border Cadre = new() {
				Name = "GsCadreFenetre",
				Background = Theme is null ? ConvertisseurStyleAvalonia.VersPinceau(Style.Fond) : Brushes.Transparent,
				CornerRadius = Theme is null && _Options.CoinsArrondis ? ConvertisseurStyleAvalonia.VersRayon(Style.Rayon) : default,
				ClipToBounds = true,
				Child = Theme is null ? Zones : new CadreGsPAvalonia(Theme, _Options.TypeBarreTitre, Titre, Zones,
					WindowState == WindowState.Maximized ? CoinsArrondisGsP.Aucun : _CoinsNormaux)
			};
			if(Theme is null && Style.Bordure is { } Bordure) {
				Cadre.BorderBrush = ConvertisseurStyleAvalonia.VersBordure(Bordure);
				Cadre.BorderThickness = ConvertisseurStyleAvalonia.VersEpaisseur(Bordure.Epaisseur);
			}
			if(Cadre.Child is Grid Grille && Theme?.ObtenirGrip(_Options.UtiliserGripSombre) is { } ImageGrip) {
				AjouterGrip(Grille, ImageGrip);
			}
			Content = Cadre;
			Closed += (_, _) => {
				_IconeTitre.Source = null;
				_IconeFenetreDecodee?.Dispose();
				_IconeFenetreDecodee = null;
			};
		}

		/// <summary>
		/// [EN] Updates an existing GsP frame without replacing the native window or its content.
		/// [FR] Met à jour un cadre GsP sans remplacer la fenêtre native ni son contenu.
		/// </summary>
		/// <remarks>
		/// [EN] Call on the UI thread; theme packs remain owned by the caller.
		/// [FR] Appeler sur le fil d’interface ; les packs restent à la charge de l’appelant.
		/// </remarks>
		public void AppliquerTheme(ThemeGsPAvalonia Theme) {
			ArgumentNullException.ThrowIfNull(Theme);
			if(ReferenceEquals(Theme, _Theme)) { return; }
			if(Content is not Border { Child: CadreGsPAvalonia Cadre }) {
				throw new InvalidOperationException("La fenêtre ne possède pas de cadre GsP.");
			}
			Cadre.AppliquerTheme(Theme, WindowState == WindowState.Maximized ? CoinsArrondisGsP.Aucun : _CoinsNormaux);
			_Theme = Theme;
			_ActualiserSprites?.Invoke();
			Bitmap? Image = Theme.ObtenirGrip(_Options.UtiliserGripSombre);
			if(_Grip is null) {
				if(Image is not null) { AjouterGrip(Cadre, Image); }
			} else {
				_Grip.Background = Image is null ? null : new ImageBrush(Image) { Stretch = Stretch.Fill };
				if(Image is not null) {
					_Grip.Width = Image.Size.Width;
					_Grip.Height = Image.Size.Height;
				}
				_Grip.IsVisible = Image is not null && CanResize && WindowState == WindowState.Normal;
			}
		}

		/**
		 * <summary>
		 *   [EN] Gets or sets the title bar image. A null value uses the window icon when decodable.
		 *   [FR] Obtient ou définit l’image du titre. Une valeur nulle reprend l’icône de la fenêtre si elle peut être décodée.
		 * </summary>
		 **/
		public IImage? ImageIconeTitre {
			get => GetValue(ImageIconeTitreProperty);
			set => SetValue(ImageIconeTitreProperty, value);
		}

		protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs Change) {
			base.OnPropertyChanged(Change);
			if(Change.Property == AfficherOmbreArrondieLinuxProperty || Change.Property == WindowStateProperty) {
				_CadreDecoreLinux?.Actualiser();
			}
			if(Change.Property == TitleProperty && _Titre is not null) {
				_Titre.Text = Title;
			} else if((Change.Property == IconProperty || Change.Property == ImageIconeTitreProperty) && _Options is not null) {
				ActualiserIconeTitre();
			} else if(Change.Property == WindowStateProperty && Content is Border { Child: CadreGsPAvalonia Cadre }) {
				var (EtatPrecedent, Etat) = Change.GetOldAndNewValue<WindowState>();
				if(EtatPrecedent == WindowState.Maximized || Etat == WindowState.Maximized) {
					Cadre.AppliquerCoins(Etat == WindowState.Maximized ? CoinsArrondisGsP.Aucun : _CoinsNormaux);
				}
			}
		}

		/**
		 * <summary>
		 *   [EN] Lets the pack draw its rounded frame while keeping the platform's resize hit areas.
		 *   [FR] Laisse le pack dessiner son cadre arrondi tout en gardant les zones de redimensionnement de la plateforme.
		 * </summary>
		 **/
		private void ConfigurerCadreArrondi() {
			if(OperatingSystem.IsWindows() && TryGetPlatformHandle() is { HandleDescriptor: "HWND" } Fenetre) {
				Background = Brushes.Transparent;
				TransparencyLevelHint = [WindowTransparencyLevel.Transparent];
				ExtendClientAreaToDecorationsHint = true;
				if(OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000)) {
					Opened += (_, _) => {
						MasquerRenduHorsClientWindows(Fenetre.Handle);
						CadreFinWindows.Installer(this, Fenetre.Handle);
					};
					PropertyChanged += (_, Changement) => {
						if(Changement.Property == WindowStateProperty && Changement.GetNewValue<WindowState>() == WindowState.Normal) {
							// [EN] Avalonia extends the native frame again after reporting the restored state.
							// [FR] Avalonia étend de nouveau le cadre natif après avoir signalé la restauration.
							Dispatcher.UIThread.Post(() => {
								if(IsVisible && WindowState == WindowState.Normal) {
									MasquerRenduHorsClientWindows(Fenetre.Handle);
								}
							});
						}
					};
				}
			} else if(OperatingSystem.IsLinux() && TryGetPlatformHandle()?.HandleDescriptor == "XID") {
				Background = Brushes.Transparent;
				TransparencyLevelHint = [WindowTransparencyLevel.Transparent];
				_CadreDecoreLinux = new CadreDecoreLinux(this, _CoinsNormaux);
				WindowDecorationsTheme = _CadreDecoreLinux.CreerTheme();
			}
		}

		/**
		 * <summary>
		 *   [EN] Suppresses the remaining DWM frame and shadow while keeping the native resize frame styles.
		 *   [FR] Masque le cadre et l’ombre DWM tout en gardant les styles natifs de redimensionnement.
		 * </summary>
		 * <param name="Fenetre">[EN] Native window handle.
		 *                       [FR] Handle natif de la fenêtre.</param>
		 **/
		private static void MasquerRenduHorsClientWindows(IntPtr Fenetre) {
			uint Politique = RenduHorsClientDesactiveDwm;
			int Resultat = DwmSetWindowAttribute(Fenetre, AttributRenduHorsClientDwm, in Politique, sizeof(uint));
			if(Resultat < 0) {
				Trace.TraceWarning($"DWM n’a pas masqué le rendu hors client de la fenêtre GsP (HRESULT 0x{Resultat:X8}).");
			}
		}

		/**
		 * <summary>
		 *   [EN] Sets a per-window Desktop Window Manager attribute.
		 *   [FR] Définit un attribut du gestionnaire de fenêtres du bureau pour une fenêtre.
		 * </summary>
		 * <param name="Fenetre">[EN] Native window handle.
		 *                       [FR] Handle natif de la fenêtre.</param>
		 * <param name="Attribut">[EN] DWM attribute identifier.
		 *                        [FR] Identifiant de l’attribut DWM.</param>
		 * <param name="Valeur">[EN] Native attribute value.
		 *                      [FR] Valeur native de l’attribut.</param>
		 * <param name="Taille">[EN] Attribute value size in bytes.
		 *                      [FR] Taille de la valeur de l’attribut en octets.</param>
		 * <returns>[EN] HRESULT reported by DWM.
		 *          [FR] Code HRESULT renvoyé par DWM.</returns>
		 **/
		[DllImport("dwmapi.dll", ExactSpelling = true)]
		private static extern int DwmSetWindowAttribute(IntPtr Fenetre, int Attribut, in uint Valeur, int Taille);

		/**
		 * <summary>
		 *   [EN] Overlays the pack grip on the frame and starts a native resize from its bottom-right corner.
		 *   [FR] Superpose la poignée du pack au cadre et lance le redimensionnement natif depuis le coin inférieur droit.
		 * </summary>
		 * <param name="Cadre">[EN] Frame laid out from the pack images.
		 *                     [FR] Cadre composé des images du pack.</param>
		 * <param name="Image">[EN] Original resize grip image.
		 *                     [FR] Image d’origine de la poignée.</param>
		 **/
		private void AjouterGrip(Grid Cadre, Bitmap Image) {
			Border Grip = new() {
				Name = "GsGripRedimensionnement",
				Background = new ImageBrush(Image) { Stretch = Stretch.Fill },
				Width = Image.Size.Width,
				Height = Image.Size.Height,
				HorizontalAlignment = HorizontalAlignment.Right,
				VerticalAlignment = VerticalAlignment.Bottom,
				Margin = new Thickness(0, 0, Math.Max(0, _Options.MargeDroiteGripRedimensionnement),
					Math.Max(0, _Options.MargeBasGripRedimensionnement)),
				Cursor = new Cursor(StandardCursorType.BottomRightCorner),
				IsVisible = CanResize && WindowState == WindowState.Normal
			};
			Grid.SetRowSpan(Grip, Cadre.RowDefinitions.Count);
			Grid.SetColumnSpan(Grip, Cadre.ColumnDefinitions.Count);
			Cadre.Children.Add(Grip);
			_Grip = Grip;

			PropertyChanged += (_, Changement) => {
				if(Changement.Property == WindowStateProperty || Changement.Property == CanResizeProperty) {
					Grip.IsVisible = Grip.Background is not null && CanResize && WindowState == WindowState.Normal;
				}
			};
			Grip.PointerPressed += (_, Evenement) => {
				if(Grip.IsVisible && Evenement.GetCurrentPoint(Grip).Properties.PointerUpdateKind == PointerUpdateKind.LeftButtonPressed) {
					Evenement.Handled = true;
					BeginResizeDrag(WindowEdge.SouthEast, Evenement);
				}
			};
		}

		private Border CreerBarreTitre(StyleFenetre Style) {
			_Titre.Name = "GsTitre";
			_Titre.Text = Title;
			_Titre.IsVisible = _Options.AfficherTitreBarreTitre;
			_Titre.VerticalAlignment = VerticalAlignment.Center;
			_Titre.ClipToBounds = true;
			_Titre.IsHitTestVisible = false;
			_Titre.TextTrimming = TextTrimming.CharacterEllipsis;
			_Titre.Foreground = new SolidColorBrush(ConvertisseurStyleAvalonia.VersCouleur(Style.BarreTitre.CouleurTitre));

			int TailleIcone = Math.Max(1, _Options.TailleIconeTitre);
			_IconeTitre.Width = TailleIcone;
			_IconeTitre.Height = TailleIcone;
			ActualiserIconeTitre();

			Border ZoneDeplacement = new() { Background = Brushes.Transparent };
			ZoneDeplacement.PointerPressed += (_, Evenement) => {
				if(!Evenement.GetCurrentPoint(ZoneDeplacement).Properties.IsLeftButtonPressed) { return; }
				if(Evenement.ClickCount == 2) { BasculerAgrandissement(); }
				else { BeginMoveDrag(Evenement); }
			};
			StackPanel Commandes = new() {
				Name = "GsCommandes",
				Orientation = Orientation.Horizontal,
				Spacing = Math.Max(0, _Options.EspacementBoutons)
			};
			if(_Options.AfficherBoutonReduire) {
				Commandes.Children.Add(CreerBouton(Style, BoutonFenetre.Reduire, "−", "Réduire", _Options.ActiverBoutonReduire,
					() => WindowState = WindowState.Minimized));
			}
			if(_Options.AfficherBoutonAgrandirRestaurer) {
				Commandes.Children.Add(CreerBouton(Style, BoutonFenetre.AgrandirRestaurer, "□", "Agrandir ou restaurer",
					_Options.ActiverBoutonAgrandirRestaurer, BasculerAgrandissement));
			}
			if(_Options.AfficherBoutonFermer) {
				Commandes.Children.Add(CreerBouton(Style, BoutonFenetre.Fermer, "×", "Fermer", _Options.ActiverBoutonFermer, Close));
			}

			return new Border {
				Name = "GsBarreTitre",
				MinHeight = _Theme is null ? Math.Max(0, Style.BarreTitre.Hauteur) : 0,
				Background = _Theme is null ? ConvertisseurStyleAvalonia.VersPinceau(Style.BarreTitre.Fond) : Brushes.Transparent,
				CornerRadius = _Theme is null && _Options.CoinsArrondis ? ConvertisseurStyleAvalonia.VersRayon(Style.BarreTitre.Rayon) : default,
				ClipToBounds = true,
				Child = new BarreTitreAvalonia(_Options, ZoneDeplacement, _Titre, _IconeTitre, Commandes,
					_Theme is not null ? Math.Max(0, _Options.MargeHautBoutons) : 0)
			};
		}

		/**
		 * <summary>
		 *   [EN] Displays the caller's title image or decodes the native window icon when available.
		 *   [FR] Affiche l’image de titre fournie ou décode l’icône native de la fenêtre si elle est disponible.
		 * </summary>
		 **/
		private void ActualiserIconeTitre() {
			Bitmap? AncienneIcone = _IconeFenetreDecodee;
			_IconeFenetreDecodee = null;
			IImage? Image = null;
			if(_Options.AfficherBarreTitre && _Options.AfficherIconeBarreTitre) {
				Image = ImageIconeTitre;
				if(Image is null && Icon is { } Icone) {
					try {
						using MemoryStream Flux = new();
						Icone.Save(Flux);
						if(Flux.Length > 0) {
							Flux.Position = 0;
							_IconeFenetreDecodee = new Bitmap(Flux);
							Image = _IconeFenetreDecodee;
						}
					} catch(Exception Erreur) when(Erreur is IOException or ArgumentException or InvalidOperationException or NotSupportedException or NotImplementedException) {
						Trace.TraceWarning($"L’icône de la fenêtre ne peut pas être affichée dans le titre GsP : {Erreur.Message}");
					}
				}
			}

			_IconeTitre.Source = Image;
			_IconeTitre.IsVisible = Image is not null;
			AncienneIcone?.Dispose();
		}

		private Button CreerBouton(StyleFenetre Style, BoutonFenetre Type, string Symbole, string Libelle, bool Actif, Action Action) {
			Button Bouton = new() {
				Name = $"Gs{Type}", Content = Symbole, IsEnabled = Actif, MinWidth = 42,
				VerticalAlignment = VerticalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center
			};
			AutomationProperties.SetName(Bouton, Libelle);
			ToolTip.SetTip(Bouton, Libelle);
			if(Style.Boutons.TryGetValue(Type.ToString(), out StyleBouton? StyleBouton)) {
				StyleEtatVisuel Normal = StyleBouton.Etats.Normal;
				Bouton.Background = ConvertisseurStyleAvalonia.VersPinceau(Normal.Fond);
				Bouton.CornerRadius = ConvertisseurStyleAvalonia.VersRayon(Normal.Rayon);
				if(Normal.CouleurTexte is { } Couleur) {
					Bouton.Foreground = new SolidColorBrush(ConvertisseurStyleAvalonia.VersCouleur(Couleur));
				}
				if(Normal.Bordure is { } Bordure) {
					Bouton.BorderBrush = ConvertisseurStyleAvalonia.VersBordure(Bordure);
					Bouton.BorderThickness = ConvertisseurStyleAvalonia.VersEpaisseur(Bordure.Epaisseur);
				}
			}
			if(_Theme is not null) {
				Border Image = new() { Name = "GsSpriteBouton", IsHitTestVisible = false };
				void Actualiser() {
					int Etat = !Bouton.IsEffectivelyEnabled ? 2 : (Bouton.IsPointerOver || Bouton.IsPressed ? 1 : 0);
					(IBrush Brosse, Size Taille) = ThemeGsPAvalonia.Sprite(_Theme!.ObtenirBouton(Type, WindowState == WindowState.Maximized), Etat);
					Image.Background = Brosse;
					Image.Width = Taille.Width;
					Image.Height = Taille.Height;
				}
				Bouton.Content = Image;
				Bouton.MinWidth = 0;
				Bouton.VerticalAlignment = VerticalAlignment.Top;
				Bouton.Theme = _ThemeBoutonGsP;
				Bouton.PropertyChanged += (_, Changement) => {
					if(Changement.Property == Button.IsPressedProperty || Changement.Property == IsPointerOverProperty || Changement.Property == IsEffectivelyEnabledProperty) { Actualiser(); }
				};
				PropertyChanged += (_, Changement) => {
					if(Changement.Property == WindowStateProperty) { Actualiser(); }
				};
				_ActualiserSprites += Actualiser;
				Actualiser();
			}
			Bouton.Click += (_, _) => Action();
			return Bouton;
		}

		private void BasculerAgrandissement() {
			if(!CanResize || !_Options.AfficherBoutonAgrandirRestaurer || !_Options.ActiverBoutonAgrandirRestaurer) { return; }
			WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
		}
	}
}
