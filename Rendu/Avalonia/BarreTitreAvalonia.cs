using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using GalacticShrine.Configuration;
using GalacticShrine.Enumeration;
using GalacticShrine.Enumerations.Apparence;

namespace GalacticShrine.Apparence.Rendu.Avalonia {

	/**
	 * <summary>
	 *   [EN] Arranges the title, icon and caption buttons using the shared appearance options.
	 *   [FR] Dispose le titre, l’icône et les boutons selon les options communes d’apparence.
	 * </summary>
	 **/
	internal sealed class BarreTitreAvalonia : Panel {

		private const int EcartApresBoutons = 4;

		private readonly OptionsApparence _Options;
		private readonly Border _ZoneDeplacement;
		private readonly TextBlock _Titre;
		private readonly Image _Icone;
		private readonly StackPanel _Commandes;
		private readonly double _MargeHautBoutons;

		/**
		 * <summary>
		 *   [EN] Keeps dragging behind the title and icon, and reserves space for the interactive buttons.
		 *   [FR] Laisse la zone de déplacement derrière le titre et l’icône et réserve la place des boutons interactifs.
		 * </summary>
		 * <param name="Options">[EN] Shared appearance options.
		 *                       [FR] Options communes d’apparence.</param>
		 * <param name="ZoneDeplacement">[EN] Background receiving title bar drag gestures.
		 *                               [FR] Fond qui reçoit les gestes de déplacement de la fenêtre.</param>
		 * <param name="Titre">[EN] Title text.
		 *                     [FR] Texte du titre.</param>
		 * <param name="Icone">[EN] Optional title bar image.
		 *                     [FR] Image facultative de la barre de titre.</param>
		 * <param name="Commandes">[EN] Caption buttons in left-to-right order.
		 *                         [FR] Boutons de fenêtre dans l’ordre de gauche à droite.</param>
		 * <param name="MargeHautBoutons">[EN] Top offset for the button group.
		 *                                [FR] Décalage haut du groupe de boutons.</param>
		 **/
		internal BarreTitreAvalonia(OptionsApparence Options, Border ZoneDeplacement, TextBlock Titre, Image Icone,
			StackPanel Commandes, double MargeHautBoutons) {
			_Options = Options;
			_ZoneDeplacement = ZoneDeplacement;
			_Titre = Titre;
			_Icone = Icone;
			_Commandes = Commandes;
			_MargeHautBoutons = MargeHautBoutons;
			_Titre.TextAlignment = Options.AlignementTitreBarreTitre switch {
				Alignement.Gauche => TextAlignment.Left,
				Alignement.Droite => TextAlignment.Right,
				_ => TextAlignment.Center
			};
			Children.Add(ZoneDeplacement);
			Children.Add(Titre);
			Children.Add(Icone);
			Children.Add(Commandes);
		}

		/** <inheritdoc/> **/
		protected override Size MeasureOverride(Size TailleDisponible) {
			_ZoneDeplacement.Measure(TailleDisponible);
			_Commandes.Measure(new Size(double.PositiveInfinity, TailleDisponible.Height));
			_Icone.Measure(TailleDisponible);
			_Titre.Measure(TailleDisponible);

			return new Size(
				Math.Max(_Titre.DesiredSize.Width, _Icone.DesiredSize.Width + _Commandes.DesiredSize.Width),
				Math.Max(Math.Max(_Titre.DesiredSize.Height, _Icone.DesiredSize.Height), _Commandes.DesiredSize.Height + _MargeHautBoutons));
		}

		/** <inheritdoc/> **/
		protected override Size ArrangeOverride(Size TailleFinale) {
			_ZoneDeplacement.Arrange(new Rect(TailleFinale));

			bool BoutonsAGauche = _Options.PositionBoutonsBarreTitre == Cote.Gauche;
			double LargeurBoutons = _Commandes.DesiredSize.Width;
			double DebutBoutons = BoutonsAGauche
				? Math.Max(0, _Options.MargeGaucheBoutons)
				: TailleFinale.Width - Math.Max(0, _Options.MargeDroiteBoutons) - LargeurBoutons;
			_Commandes.Arrange(new Rect(DebutBoutons, _MargeHautBoutons, LargeurBoutons, Math.Max(0, TailleFinale.Height - _MargeHautBoutons)));

			double LimiteGauche = 0;
			double LimiteDroite = TailleFinale.Width;
			if(_Commandes.Children.Count != 0) {
				double Ecart = _Commandes.Spacing + EcartApresBoutons;
				if(BoutonsAGauche) {
					LimiteGauche = DebutBoutons + LargeurBoutons + Ecart;
				} else {
					LimiteDroite = DebutBoutons - Ecart;
				}
			}

			double MargeTitreGauche = Math.Max(0, _Options.MargeGaucheTitreBarreTitre);
			double MargeTitreDroite = Math.Max(0, _Options.MargeDroiteTitreBarreTitre);
			if(_Icone.IsVisible) {
				bool IconeAGauche = _Options.PositionIconeBarreTitre == Cote.Gauche;
				Size TailleIcone = _Icone.DesiredSize;
				double X = IconeAGauche
					? Math.Max(LimiteGauche, Math.Max(0, _Options.MargeGaucheIconeTitre))
					: Math.Min(LimiteDroite, TailleFinale.Width - Math.Max(0, _Options.MargeDroiteIconeTitre)) - TailleIcone.Width;
				double Y = (TailleFinale.Height - TailleIcone.Height) / 2 + _Options.DecalageVerticalTitre;
				_Icone.Arrange(new Rect(new Point(X, Y), TailleIcone));
				if(IconeAGauche) {
					LimiteGauche = X + TailleIcone.Width + MargeTitreGauche;
				} else {
					LimiteDroite = X - MargeTitreDroite;
				}
			}

			LimiteGauche = Math.Max(LimiteGauche, MargeTitreGauche);
			LimiteDroite = Math.Min(LimiteDroite, TailleFinale.Width - MargeTitreDroite);
			if(_Titre.TextAlignment == TextAlignment.Center) {
				// [EN] Keep the title centered in the full window when one side reserves more space.
				// [FR] Centre le titre dans la fenêtre entière quand un côté réserve plus de place.
				double Marge = Math.Max(LimiteGauche, TailleFinale.Width - LimiteDroite);
				LimiteGauche = Marge;
				LimiteDroite = TailleFinale.Width - Marge;
			}

			_Titre.Arrange(new Rect(LimiteGauche, _Options.DecalageVerticalTitre, Math.Max(0, LimiteDroite - LimiteGauche), TailleFinale.Height));
			return TailleFinale;
		}
	}
}
