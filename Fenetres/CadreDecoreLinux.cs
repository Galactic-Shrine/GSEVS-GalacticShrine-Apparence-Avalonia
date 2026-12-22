using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Media;
using Avalonia.Styling;

namespace GalacticShrine.Apparence.Fenetres {

	/// <summary>
	/// [EN] Paints the X11 decorations of one GsP window without changing resize geometry.
	/// [FR] Dessine les décorations X11 d’une fenêtre GsP sans modifier la géométrie de redimensionnement.
	/// </summary>
	internal sealed class CadreDecoreLinux : IWindowDrawnDecorationsTemplate {
		private const double Rayon = 7;
		private static readonly BoxShadows _Ombre = BoxShadows.Parse("0 2 7 0 #49000000");
		private readonly FenetreAvalonia _Fenetre;
		private readonly CoinsArrondisGsP _Coins;
		private Border? _SupportOmbre;

		internal CadreDecoreLinux(FenetreAvalonia Fenetre, CoinsArrondisGsP Coins) {
			_Fenetre = Fenetre;
			_Coins = Coins;
		}

		internal ControlTheme CreerTheme() => new(typeof(WindowDrawnDecorations)) {
			Setters = {
				new Setter(WindowDrawnDecorations.TemplateProperty, this),
				new Setter(WindowDrawnDecorations.DefaultFrameThicknessProperty, new Thickness(1)),
				new Setter(WindowDrawnDecorations.DefaultShadowThicknessProperty, new Thickness(8))
			}
		};

		TemplateResult<WindowDrawnDecorationsContent> IWindowDrawnDecorationsTemplate.Build() {
			// [EN] Create a shadow surface with no stroke from the first render.
			// [FR] Crée un support d’ombre sans trait dès le premier rendu.
			Border Support = new() {
				Background = Brushes.Transparent,
				BorderBrush = Brushes.Transparent,
				BorderThickness = default,
				IsHitTestVisible = false,
				[!Border.MarginProperty] = new TemplateBinding(WindowDrawnDecorations.ShadowThicknessProperty),
				[!Border.IsVisibleProperty] = new TemplateBinding(WindowDrawnDecorations.HasShadowProperty)
			};
			_SupportOmbre = Support;
			Actualiser();
			NameScope Portee = new();
			Portee.Complete();
			return new(new WindowDrawnDecorationsContent { Underlay = Support }, Portee);
		}

		object? ITemplate.Build() => ((IWindowDrawnDecorationsTemplate)this).Build().Result;

		internal void Actualiser() {
			if(_SupportOmbre is not { } Support) { return; }

			bool OmbreVisible = _Fenetre.AfficherOmbreArrondieLinux && _Fenetre.WindowState == WindowState.Normal;
			Support.BoxShadow = OmbreVisible ? _Ombre : default;
			Support.CornerRadius = OmbreVisible ? new CornerRadius(
				_Coins.HasFlag(CoinsArrondisGsP.HautGauche) ? Rayon : 0,
				_Coins.HasFlag(CoinsArrondisGsP.HautDroite) ? Rayon : 0,
				_Coins.HasFlag(CoinsArrondisGsP.BasDroite) ? Rayon : 0,
				_Coins.HasFlag(CoinsArrondisGsP.BasGauche) ? Rayon : 0) : default;
		}
	}
}
