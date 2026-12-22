using System;
using System.Runtime.InteropServices;
using Avalonia.Controls;

namespace GalacticShrine.Apparence.Fenetres {
	internal static class CadreFinWindows {
		private const int Bordure = 1;
		private const uint CalculerCadre = 0x0083, TesterBord = 0x0084, Detruire = 0x0082;
		private static readonly SousClasse Proc = Traiter;
		private const nuint Id = 0x47534346;

		internal static void Installer(Window Fenetre, IntPtr Hwnd) {
			if(!GetClientRect(Hwnd, out Rectangle Client) || !SetWindowSubclass(Hwnd, Proc, Id, 0)) { return; }
			// [EN] Preserve the requested client size when switching frame dimensions.
			// [FR] Conserver la taille utile demandée lors du changement de cadre.
			SetWindowPos(Hwnd, IntPtr.Zero, 0, 0, Client.Droite + 2 * Bordure, Client.Bas + 2 * Bordure,
				0x0036u | (Fenetre.WindowState == WindowState.Normal ? 0u : 1u));
		}

		private static IntPtr Traiter(IntPtr Hwnd, uint Message, IntPtr WParam, IntPtr LParam, nuint Identifiant, nuint Donnees) {
			if(Message == Detruire) { RemoveWindowSubclass(Hwnd, Proc, Id); }
			if(Message == CalculerCadre && LParam != IntPtr.Zero && !IsZoomed(Hwnd) && !IsIconic(Hwnd)) {
				Rectangle Propose = Marshal.PtrToStructure<Rectangle>(LParam);
				DefSubclassProc(Hwnd, Message, WParam, LParam);
				Propose.Gauche += Bordure; Propose.Haut += Bordure;
				Propose.Droite -= Bordure; Propose.Bas -= Bordure;
				Marshal.StructureToPtr(Propose, LParam, false);
				return IntPtr.Zero;
			}
			IntPtr Resultat = DefSubclassProc(Hwnd, Message, WParam, LParam);
			if(Message != TesterBord || Resultat != new IntPtr(1) || IsZoomed(Hwnd) || IsIconic(Hwnd) ||
				(GetWindowLongW(Hwnd, -16) & 0x00040000) == 0 || !GetWindowRect(Hwnd, out Rectangle Bords)) { return Resultat; }
			long Point = LParam.ToInt64();
			int X = unchecked((short)Point), Y = unchecked((short)(Point >> 16));
			if(X < Bords.Gauche || X >= Bords.Droite || Y < Bords.Haut || Y >= Bords.Bas) { return Resultat; }
			uint Dpi = GetDpiForWindow(Hwnd);
			int Horizontal = Math.Max(1, GetSystemMetricsForDpi(32, Dpi) + GetSystemMetricsForDpi(92, Dpi));
			int Vertical = Math.Max(1, GetSystemMetricsForDpi(33, Dpi) + GetSystemMetricsForDpi(92, Dpi));
			bool Gauche = X < Bords.Gauche + Horizontal, Droite = X >= Bords.Droite - Horizontal;
			bool Haut = Y < Bords.Haut + Vertical, Bas = Y >= Bords.Bas - Vertical;
			int Zone = Haut ? Gauche ? 13 : Droite ? 14 : 12 :
				Bas ? Gauche ? 16 : Droite ? 17 : 15 : Gauche ? 10 : Droite ? 11 : 1;
			return new IntPtr(Zone);
		}

		[StructLayout(LayoutKind.Sequential)] private struct Rectangle { internal int Gauche, Haut, Droite, Bas; }
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate IntPtr SousClasse(IntPtr Hwnd, uint Message, IntPtr WParam, IntPtr LParam, nuint Id, nuint Donnees);
		[DllImport("comctl32.dll")] [return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SetWindowSubclass(IntPtr Hwnd, SousClasse Proc, nuint Id, nuint Donnees);
		[DllImport("comctl32.dll")] [return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool RemoveWindowSubclass(IntPtr Hwnd, SousClasse Proc, nuint Id);
		[DllImport("comctl32.dll")] private static extern IntPtr DefSubclassProc(IntPtr Hwnd, uint Message, IntPtr WParam, IntPtr LParam);
		[DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool GetWindowRect(IntPtr Hwnd, out Rectangle Valeur);
		[DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool GetClientRect(IntPtr Hwnd, out Rectangle Valeur);
		[DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool IsZoomed(IntPtr Hwnd);
		[DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool IsIconic(IntPtr Hwnd);
		[DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool SetWindowPos(IntPtr Hwnd, IntPtr Apres, int X, int Y, int Largeur, int Hauteur, uint Drapeaux);
		[DllImport("user32.dll", ExactSpelling = true)] private static extern int GetWindowLongW(IntPtr Hwnd, int Indice);
		[DllImport("user32.dll")] private static extern uint GetDpiForWindow(IntPtr Hwnd);
		[DllImport("user32.dll")] private static extern int GetSystemMetricsForDpi(int Indice, uint Dpi);
	}
}
