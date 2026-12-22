using System;
using System.Collections.Generic;
using System.IO;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using GalacticShrine.Enumerations.Apparence;
using GalacticShrine.Exceptions.GsP;
using PaquetGsP = GalacticShrine.GsP.GsP;

namespace GalacticShrine.Apparence.Avalonia.Themes {

	/// <summary>
	/// [EN] Owns the decoded images of an existing GsP window theme.
	/// [FR] Gère la durée de vie des images d’un thème de fenêtre GsP existant.
	/// </summary>
	public sealed class ThemeGsPAvalonia : IDisposable {

		private const string GripClair = "Controleur/GripDeRedimensionnement.png";
		private const string GripSombre = "Controleur/GripDeRedimensionnementSombre.png";

		private readonly Dictionary<string, Bitmap> _Images = new(StringComparer.Ordinal);
		private bool _Libere;

		private ThemeGsPAvalonia() { }

		public static ThemeGsPAvalonia Charger(string Chemin) {
			ArgumentException.ThrowIfNullOrWhiteSpace(Chemin);
			ThemeGsPAvalonia Theme = new();
			try {
				using PaquetGsP Paquet = new();
				Paquet.Ouvrir(Chemin);
				foreach(string Ressource in Ressources()) {
					using MemoryStream Flux = new(Paquet.Lire(Ressource), writable: false);
					Theme._Images.Add(Ressource, new Bitmap(Flux));
				}
				foreach(string Ressource in new[] { GripClair, GripSombre }) {
					try {
						using MemoryStream Flux = new(Paquet.Lire(Ressource), writable: false);
						Theme._Images.Add(Ressource, new Bitmap(Flux));
					} catch(GspFichierIntrouvableException) {
						// [EN] Existing packs may omit either resize grip image.
						// [FR] Un pack existant peut omettre l’une ou l’autre image de poignée.
					}
				}
				return Theme;
			} catch {
				Theme.Dispose();
				throw;
			}
		}

		private static IEnumerable<string> Ressources() {
			yield return "Fenetre/Fonds.png";
			foreach(string Cote in new[] { "Haut", "Bas", "Gauche", "Droite" }) {
				yield return $"Fenetre/Bordure{Cote}.png";
			}
			foreach(string Forme in new[] { "Arrondi", "Carre" }) {
				foreach(string Coin in new[] { "HautGauche", "HautDroite", "BasGauche", "BasDroite" }) {
					yield return $"Fenetre/{Forme}/Bordure{Coin}.png";
				}
				for(int Type = 1; Type <= 3; Type++) {
					yield return $"BarreTitre/{Forme}/BordureGaucheBarreTitreType{Type}.png";
					yield return $"BarreTitre/{Forme}/BordureDroiteBarreTitreType{Type}.png";
				}
			}
			for(int Type = 1; Type <= 3; Type++) {
				yield return $"BarreTitre/BordureBarreTitreType{Type}.png";
			}
			foreach(string Bouton in new[] { "Fermeture", "Reduir", "EcranPlein", "EcranNormal" }) {
				yield return $"Controleur/{Bouton}.png";
			}
		}

		internal Bitmap Obtenir(string Ressource) {
			ObjectDisposedException.ThrowIf(_Libere, this);
			return _Images[Ressource];
		}

		/**
		 * <summary>
		 *   [EN] Selects the requested resize grip, with the other variant as a fallback.
		 *   [FR] Sélectionne la poignée demandée et utilise l’autre variante en secours.
		 * </summary>
		 * <param name="Sombre">[EN] Whether to prefer the dark grip.
		 *                      [FR] Indique si la poignée sombre est préférée.</param>
		 * <returns>[EN] The pack image, or <c>null</c> if both variants are absent.
		 *          [FR] L’image du pack, ou <c>null</c> si les deux variantes sont absentes.</returns>
		 **/
		internal Bitmap? ObtenirGrip(bool Sombre) {
			ObjectDisposedException.ThrowIf(_Libere, this);
			return _Images.GetValueOrDefault(Sombre ? GripSombre : GripClair) ??
				_Images.GetValueOrDefault(Sombre ? GripClair : GripSombre);
		}

		internal static ImageBrush Tuile(Bitmap Image) => new(Image) {
			TileMode = TileMode.Tile,
			Stretch = Stretch.Fill,
			AlignmentX = AlignmentX.Left,
			AlignmentY = AlignmentY.Top,
			DestinationRect = new RelativeRect(0, 0, Image.Size.Width, Image.Size.Height, RelativeUnit.Absolute)
		};

		internal Bitmap ObtenirBouton(BoutonFenetre Type, bool Agrandie) => Obtenir("Controleur/" + (Type switch {
			BoutonFenetre.Fermer => "Fermeture.png",
			BoutonFenetre.Reduire => "Reduir.png",
			_ => Agrandie ? "EcranNormal.png" : "EcranPlein.png"
		}));

		internal static (ImageBrush Brosse, Size Taille) Sprite(Bitmap Image, int Etat) {
			const int NombreEtats = 3;
			Size Taille = Image.Size;
			bool Vertical = Image.PixelSize.Height % NombreEtats == 0 && (Image.PixelSize.Width % NombreEtats != 0 || Image.PixelSize.Height > Image.PixelSize.Width);
			double Largeur = Vertical ? Taille.Width : Taille.Width / NombreEtats;
			double Hauteur = Vertical ? Taille.Height / NombreEtats : Taille.Height;
			ImageBrush Brosse = new(Image) {
				Stretch = Stretch.Fill,
				SourceRect = new RelativeRect(Vertical ? 0 : Etat * Largeur, Vertical ? Etat * Hauteur : 0,
					Largeur, Hauteur, RelativeUnit.Absolute)
			};
			return (Brosse, new Size(Largeur, Hauteur));
		}

		public void Dispose() {
			if(_Libere) { return; }
			_Libere = true;
			foreach(Bitmap Image in _Images.Values) { Image.Dispose(); }
			_Images.Clear();
		}
	}
}
