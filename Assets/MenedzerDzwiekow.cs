using UnityEngine;

public class MenedzerDzwiekow : MonoBehaviour {
    public static MenedzerDzwiekow Instancja;

    private AudioSource zrodloAudio;
    private AudioClip dzwiekOdbicia;
    private AudioClip dzwiekNowejKuli;
    private AudioClip dzwiekPrzegranej;

    void Awake()
    {
        Instancja = this;
        zrodloAudio = gameObject.AddComponent<AudioSource>();
        zrodloAudio.playOnAwake = false;

        // Generujemy 3 efekty dŸwiêkowe bezpoœrednio z kodu
        dzwiekOdbicia = StworzTon(420f, 320f, 0.06f, 0.15f);     // Krótkie, ciche odbicie
        dzwiekNowejKuli = StworzTon(520f, 880f, 0.22f, 0.35f);   // Rosn¹cy sygna³ nowej kuli
        dzwiekPrzegranej = StworzTon(350f, 90f, 0.55f, 0.5f);    // Opadaj¹cy dŸwiêk zderzenia
    }

    AudioClip StworzTon(float czestotliwoscStart, float czestotliwoscKoniec, float czasTrwania, float glosnosc)
    {
        int probkowanie = 44100;
        int liczbaProbek = Mathf.CeilToInt(probkowanie * czasTrwania);
        float[] probki = new float[liczbaProbek];

        for (int i = 0; i < liczbaProbek; i++)
        {
            float postep = (float)i / liczbaProbek;
            float aktualnaCzestotliwosc = Mathf.Lerp(czestotliwoscStart, czestotliwoscKoniec, postep);
            float wygaszenie = 1f - postep; // P³ynne wyciszenie na koñcu, bez trzasków
            probki[i] = Mathf.Sin(2f * Mathf.PI * aktualnaCzestotliwosc * (i / (float)probkowanie)) * glosnosc * wygaszenie;
        }

        AudioClip klip = AudioClip.Create("Dzwiek", liczbaProbek, 1, probkowanie, false);
        klip.SetData(probki, 0);
        return klip;
    }

    public void GrajOdbicie()
    {
        if (dzwiekOdbicia != null)
        {
            // Lekka losowa zmiana wysokoœci tonu, ¿eby odbicia brzmia³y naturalnie
            zrodloAudio.pitch = Random.Range(0.9f, 1.15f);
            zrodloAudio.PlayOneShot(dzwiekOdbicia);
        }
    }

    public void GrajNowaKula()
    {
        if (dzwiekNowejKuli != null)
        {
            zrodloAudio.pitch = 1f;
            zrodloAudio.PlayOneShot(dzwiekNowejKuli);
        }
    }

    public void GrajPrzegrana()
    {
        if (dzwiekPrzegranej != null)
        {
            zrodloAudio.pitch = 1f;
            zrodloAudio.PlayOneShot(dzwiekPrzegranej);
        }
    }
}
