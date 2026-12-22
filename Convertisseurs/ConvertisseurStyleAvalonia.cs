using System;
using Avalonia;
using Avalonia.Media;
using GalacticShrine.Apparence.Graphisme;
using GalacticShrine.Apparence.Styles;
using GalacticShrine.Enumerations.Graphisme;
using GalacticShrine.Geometrie;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.Avalonia.Convertisseurs {

	/// <summary>
	/// [EN] Translates the engine's portable window styles to Avalonia values.
	/// [FR] Convertit les styles de fenêtre portables du moteur en valeurs Avalonia.
	/// </summary>
	public static class ConvertisseurStyleAvalonia {

		public static Color VersCouleur(Couleur Valeur) => Color.FromArgb(Valeur.A, Valeur.R, Valeur.G, Valeur.B);

		public static Thickness VersEpaisseur(Epaisseur Valeur) => new(Valeur.Gauche, Valeur.Haut, Valeur.Droite, Valeur.Bas);

		public static CornerRadius VersRayon(Rayon Valeur) => new(Valeur.HautGauche, Valeur.HautDroite, Valeur.BasDroite, Valeur.BasGauche);

		public static IBrush VersPinceau(StyleFond Fond) {
			ArgumentNullException.ThrowIfNull(Fond);
			double Opacite = double.IsFinite(Fond.Opacite) ? Math.Clamp(Fond.Opacite, 0, 1) : 1;
			return Fond.Degrade is { } Degrade
				? VersDegrade(Degrade, Opacite)
				: new SolidColorBrush(Fond.Couleur is { } Couleur ? VersCouleur(Couleur) : Colors.Transparent, Opacite);
		}

		public static IBrush VersBordure(Bordure Bordure) => Bordure.Degrade is { } Degrade
			? VersDegrade(Degrade, 1)
			: new SolidColorBrush(VersCouleur(Bordure.Couleur));

		private static IBrush VersDegrade(Degrade Degrade, double Opacite) {
			GradientStops Arrets = new();
			foreach(ArretDegrade Arret in Degrade.Arrets) {
				Arrets.Add(new GradientStop(VersCouleur(Arret.Couleur), Arret.Position));
			}
			if(Degrade.Type == TypeDegrade.Radial) {
				return new RadialGradientBrush { GradientStops = Arrets, Opacity = Opacite };
			}

			(double X1, double Y1, double X2, double Y2) = Degrade.Orientation switch {
				OrientationDegrade.Vertical => (0, 0, 0, 1),
				OrientationDegrade.DiagonaleDescendante => (0, 0, 1, 1),
				OrientationDegrade.DiagonaleMontante => (0, 1, 1, 0),
				_ => (0, 0, 1, 0)
			};
			return new LinearGradientBrush {
				StartPoint = new RelativePoint(X1, Y1, RelativeUnit.Relative),
				EndPoint = new RelativePoint(X2, Y2, RelativeUnit.Relative),
				GradientStops = Arrets,
				Opacity = Opacite
			};
		}
	}
}
