using System;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using GalacticShrine.Apparence.Avalonia.Themes;
using GalacticShrine.Apparence.Fenetres;

namespace GalacticShrine.Apparence.Rendu.Avalonia {

	/**
	 * <summary>
	 *   [EN] Lays out the GsP frame and swaps the corner images in place.
	 *   [FR] Dispose le cadre GsP et remplace les images des coins en place.
	 * </summary>
	 **/
	internal sealed class CadreGsPAvalonia : Grid {

		private ThemeGsPAvalonia _Theme;
		private readonly string _DossierHaut;
		private readonly string _FichierHautGauche;
		private readonly string _FichierHautDroite;
		private readonly string _FichierHaut;
		private Bitmap _Haut;
		private Bitmap _Bas;
		private Bitmap _Gauche;
		private Bitmap _Droite;
		private readonly Border _HautGauche;
		private readonly Border _HautDroite;
		private readonly Border _BasGauche;
		private readonly Border _BasDroite;

		/**
		 * <summary>
		 *   [EN] Composes the frame at the original dimensions of the pack images.
		 *   [FR] Compose le cadre aux dimensions d’origine des images du pack.
		 * </summary>
		 * <param name="Theme">[EN] Loaded pack.
		 *                     [FR] Pack chargé.</param>
		 * <param name="TypeBarreTitre">[EN] Requested title bar variant.
		 *                              [FR] Variante de barre de titre demandée.</param>
		 * <param name="Titre">[EN] Optional title bar above the top row.
		 *                     [FR] Barre de titre facultative superposée à la rangée du haut.</param>
		 * <param name="Contenu">[EN] Content inside the frame.
		 *                       [FR] Contenu à l’intérieur du cadre.</param>
		 * <param name="Coins">[EN] Initial rounded corners.
		 *                     [FR] Coins arrondis à l’ouverture.</param>
		 **/
		internal CadreGsPAvalonia(ThemeGsPAvalonia Theme, int TypeBarreTitre, Control? Titre, Control Contenu, CoinsArrondisGsP Coins) {
			_Theme = Theme;
			int Type = Math.Clamp(TypeBarreTitre, 1, 3);
			_DossierHaut = Titre is null ? "Fenetre" : "BarreTitre";
			_FichierHautGauche = Titre is null ? "BordureHautGauche.png" : $"BordureGaucheBarreTitreType{Type}.png";
			_FichierHautDroite = Titre is null ? "BordureHautDroite.png" : $"BordureDroiteBarreTitreType{Type}.png";
			_FichierHaut = Titre is null ? "Fenetre/BordureHaut.png" : $"BarreTitre/BordureBarreTitreType{Type}.png";
			_Haut = Theme.Obtenir(_FichierHaut);
			_Bas = Theme.Obtenir("Fenetre/BordureBas.png");
			_Gauche = Theme.Obtenir("Fenetre/BordureGauche.png");
			_Droite = Theme.Obtenir("Fenetre/BordureDroite.png");

			Name = "GsCadreImages";
			RowDefinitions = new RowDefinitions("0,*,0");
			ColumnDefinitions = new ColumnDefinitions("0,*,0");
			_HautGauche = Placer("GsCoinHautGauche", 0, 0);
			Placer("GsTitreImage", 0, 1, _Haut);
			_HautDroite = Placer("GsCoinHautDroite", 0, 2);
			Placer("GsBordureGauche", 1, 0, _Gauche);
			Placer("GsFondImage", 1, 1, Theme.Obtenir("Fenetre/Fonds.png"), Contenu);
			Placer("GsBordureDroite", 1, 2, _Droite);
			_BasGauche = Placer("GsCoinBasGauche", 2, 0);
			Placer("GsBordureBas", 2, 1, _Bas);
			_BasDroite = Placer("GsCoinBasDroite", 2, 2);
			if(Titre is not null) {
				SetColumnSpan(Titre, ColumnDefinitions.Count);
				Children.Add(Titre);
			}
			AppliquerCoins(Coins);
		}

		internal void AppliquerTheme(ThemeGsPAvalonia Theme, CoinsArrondisGsP Coins) {
			_Theme = Theme;
			_Haut = Theme.Obtenir(_FichierHaut);
			_Bas = Theme.Obtenir("Fenetre/BordureBas.png");
			_Gauche = Theme.Obtenir("Fenetre/BordureGauche.png");
			_Droite = Theme.Obtenir("Fenetre/BordureDroite.png");
			foreach(var Enfant in Children) {
				if(Enfant is not Border Case) { continue; }
				Bitmap? Image = Case.Name switch {
					"GsTitreImage" => _Haut,
					"GsBordureBas" => _Bas,
					"GsBordureGauche" => _Gauche,
					"GsBordureDroite" => _Droite,
					"GsFondImage" => Theme.Obtenir("Fenetre/Fonds.png"),
					_ => null
				};
				if(Image is not null) { Case.Background = ThemeGsPAvalonia.Tuile(Image); }
			}
			AppliquerCoins(Coins);
		}

		/**
		 * <summary>
		 *   [EN] Applies each corner image and updates the adjoining frame measurements.
		 *   [FR] Applique l’image de chaque coin et actualise les dimensions du cadre qui l’entoure.
		 * </summary>
		 * <param name="Coins">[EN] Corners to display as rounded in this state.
		 *                     [FR] Coins à afficher arrondis dans cet état.</param>
		 **/
		internal void AppliquerCoins(CoinsArrondisGsP Coins) {
			Bitmap HautGauche = ObtenirCoin(_DossierHaut, _FichierHautGauche, Coins.HasFlag(CoinsArrondisGsP.HautGauche));
			Bitmap HautDroite = ObtenirCoin(_DossierHaut, _FichierHautDroite, Coins.HasFlag(CoinsArrondisGsP.HautDroite));
			Bitmap BasGauche = ObtenirCoin("Fenetre", "BordureBasGauche.png", Coins.HasFlag(CoinsArrondisGsP.BasGauche));
			Bitmap BasDroite = ObtenirCoin("Fenetre", "BordureBasDroite.png", Coins.HasFlag(CoinsArrondisGsP.BasDroite));
			_HautGauche.Background = ThemeGsPAvalonia.Tuile(HautGauche);
			_HautDroite.Background = ThemeGsPAvalonia.Tuile(HautDroite);
			_BasGauche.Background = ThemeGsPAvalonia.Tuile(BasGauche);
			_BasDroite.Background = ThemeGsPAvalonia.Tuile(BasDroite);
			RowDefinitions[0].Height = new GridLength(Math.Max(_Haut.Size.Height, Math.Max(HautGauche.Size.Height, HautDroite.Size.Height)));
			RowDefinitions[2].Height = new GridLength(Math.Max(_Bas.Size.Height, Math.Max(BasGauche.Size.Height, BasDroite.Size.Height)));
			ColumnDefinitions[0].Width = new GridLength(Math.Max(_Gauche.Size.Width, Math.Max(HautGauche.Size.Width, BasGauche.Size.Width)));
			ColumnDefinitions[2].Width = new GridLength(Math.Max(_Droite.Size.Width, Math.Max(HautDroite.Size.Width, BasDroite.Size.Width)));
		}

		private Bitmap ObtenirCoin(string Dossier, string Fichier, bool Arrondi) =>
			_Theme.Obtenir($"{Dossier}/{(Arrondi ? "Arrondi" : "Carre")}/{Fichier}");

		private Border Placer(string Nom, int Ligne, int Colonne, Bitmap? Image = null, Control? Contenu = null) {
			Border Case = new() { Name = Nom, Child = Contenu, ClipToBounds = true };
			if(Image is not null) {
				Case.Background = ThemeGsPAvalonia.Tuile(Image);
			}
			SetRow(Case, Ligne);
			SetColumn(Case, Colonne);
			Children.Add(Case);
			return Case;
		}
	}
}
