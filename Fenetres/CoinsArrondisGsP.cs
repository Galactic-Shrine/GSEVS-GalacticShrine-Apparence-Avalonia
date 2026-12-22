using System;

namespace GalacticShrine.Apparence.Fenetres {

	/**
	 * <summary>
	 *   [EN] Selects the corners drawn with the pack's rounded images in the normal window state.
	 *   [FR] Sélectionne les coins dessinés avec les images arrondies du pack en mode normal.
	 * </summary>
	 **/
	[Flags]
	public enum CoinsArrondisGsP {
		/**
		 * <summary>
		 *   [EN] All four corners use square images.
		 *   [FR] Les quatre coins utilisent les images carrées.
		 * </summary>
		 **/
		Aucun = 0,
		/**
		 * <summary>
		 *   [EN] Use the rounded top-left image.
		 *   [FR] Utilise l’image arrondie en haut à gauche.
		 * </summary>
		 **/
		HautGauche = 1,
		/**
		 * <summary>
		 *   [EN] Use the rounded top-right image.
		 *   [FR] Utilise l’image arrondie en haut à droite.
		 * </summary>
		 **/
		HautDroite = 2,
		/**
		 * <summary>
		 *   [EN] Use the rounded bottom-left image.
		 *   [FR] Utilise l’image arrondie en bas à gauche.
		 * </summary>
		 **/
		BasGauche = 4,
		/**
		 * <summary>
		 *   [EN] Use the rounded bottom-right image.
		 *   [FR] Utilise l’image arrondie en bas à droite.
		 * </summary>
		 **/
		BasDroite = 8,
		/**
		 * <summary>
		 *   [EN] All four corners use rounded images.
		 *   [FR] Les quatre coins utilisent les images arrondies.
		 * </summary>
		 **/
		Tous = HautGauche | HautDroite | BasGauche | BasDroite
	}
}
