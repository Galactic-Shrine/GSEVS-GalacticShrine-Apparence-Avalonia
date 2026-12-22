using System;
using Avalonia.Controls;
using Avalonia.Media;
using GalacticShrine.Apparence.Templates;

namespace GalacticShrine.Apparence.Avalonia.Convertisseurs {

	/// <summary>
	/// [EN] Projects the current appearance palette into scoped Avalonia resources.
	/// [FR] Convertit la palette d’apparence active en ressources Avalonia locales.
	/// </summary>
	public static class AdaptateurTemplateAvalonia {

		public static ResourceDictionary CreerRessources(MoteurTemplateApparence Moteur) {
			ArgumentNullException.ThrowIfNull(Moteur);
			ResourceDictionary Ressources = new();

			foreach(var Entree in Moteur.TemplateActuel.Couleurs) {
				var Couleur = Entree.Value;
				Color Teinte = Color.FromArgb(Couleur.A, Couleur.R, Couleur.G, Couleur.B);
				Ressources.Add($"Gs.Apparence.Color.{Entree.Key}", Teinte);
				Ressources.Add($"Gs.Apparence.Brush.{Entree.Key}", new SolidColorBrush(Teinte));
			}

			return Ressources;
		}
	}
}
