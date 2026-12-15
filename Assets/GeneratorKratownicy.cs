using UnityEngine;

public class GeneratorKratownicy : MonoBehaviour {
    public Color kolorLinii = new Color(0.2f, 0.8f, 1f, 1f); // Jasnoniebieska siatka
    public Color kolorTla = new Color(0.08f, 0.09f, 0.12f, 1f); // Ciemne t³o
    public int liczbaKratek = 10; // Ile kwadratów na jednej œcianie

    void Start()
    {
        int rozmiarTekstury = 512;
        Texture2D tekstura = new Texture2D(rozmiarTekstury, rozmiarTekstury);
        int krok = rozmiarTekstury / liczbaKratek;

        for (int y = 0; y < rozmiarTekstury; y++)
        {
            for (int x = 0; x < rozmiarTekstury; x++)
            {
                // Rysuje liniê o gruboœci 3 pikseli na krawêdziach ka¿dej kratki
                if (x % krok < 3 || y % krok < 3)
                    tekstura.SetPixel(x, y, kolorLinii);
                else
                    tekstura.SetPixel(x, y, kolorTla);
            }
        }
        tekstura.Apply();

        // Nak³ada siatkê na wszystkie widoczne œciany wewn¹trz obiektu Arena
        foreach (Renderer rend in GetComponentsInChildren<Renderer>())
        {
            rend.material.mainTexture = tekstura;
        }
    }
}
