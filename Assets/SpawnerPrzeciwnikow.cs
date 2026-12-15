using UnityEngine;
using UnityEngine.SceneManagement;

public class SpawnerPrzeciwnikow : MonoBehaviour {
    public GameObject prefabPrzeciwnika;
    public float czasMiedzyKulkami = 4f;
    public int maksKulek = 15;
    public float bezpiecznyDystans = 6f;

    private Transform gracz;
    private int aktualnaLiczbaKulek = 0;
    private float czasPrzetrwania = 0f;
    private float licznikDoKolejnej = 0.5f;
    private bool czyKoniecGry = false;

    private GUIStyle stylTekst;
    private GUIStyle stylTekstCien;
    private GUIStyle stylOstrzezenie;
    private GUIStyle stylGameOver;

    void Start()
    {
        Time.timeScale = 1f;
        GameObject obiektGracza = GameObject.Find("Gracz");
        if (obiektGracza != null) gracz = obiektGracza.transform;
    }

    void Update()
    {
        if (czyKoniecGry)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            return;
        }

        czasPrzetrwania += Time.deltaTime;

        if (aktualnaLiczbaKulek < maksKulek)
        {
            licznikDoKolejnej -= Time.deltaTime;
            if (licznikDoKolejnej <= 0f)
            {
                StworzKulke();
                licznikDoKolejnej = czasMiedzyKulkami;
            }
        }
    }

    public void ZakonczGre()
    {
        if (czyKoniecGry) return;
        czyKoniecGry = true;
        Time.timeScale = 0f;

        GameObject muzyka = GameObject.Find("MuzykaWTle");
        if (muzyka != null) muzyka.GetComponent<AudioSource>().Stop();
    }


    string ObliczOcene(float czas)
    {
        if (czas < 15f) return "F";
        if (czas < 30f) return "D";
        if (czas < 45f) return "C";
        if (czas < 60f) return "B";
        if (czas < 75f) return "A";
        return "A+";
    }

    void StworzKulke()
    {
        if (aktualnaLiczbaKulek >= maksKulek) return;

        Vector3 pozycjaStartowa = Vector3.zero;
        int proby = 0;

        do
        {
            pozycjaStartowa = new Vector3(
                Random.Range(-8f, 8f),
                Random.Range(-8f, 8f),
                Random.Range(-8f, 8f)
            );
            proby++;
        }
        while (gracz != null && Vector3.Distance(pozycjaStartowa, gracz.position) < bezpiecznyDystans && proby < 25);

        Instantiate(prefabPrzeciwnika, pozycjaStartowa, Quaternion.identity);
        aktualnaLiczbaKulek++;
        Instantiate(prefabPrzeciwnika, pozycjaStartowa, Quaternion.identity);
        aktualnaLiczbaKulek++;

        if (MenedzerDzwiekow.Instancja != null)
            MenedzerDzwiekow.Instancja.GrajNowaKula();
    }

    void OnGUI()
    {
        if (stylTekst == null)
        {
            stylTekst = new GUIStyle(GUI.skin.label);
            stylTekst.fontSize = 32;
            stylTekst.fontStyle = FontStyle.Bold;
            stylTekst.alignment = TextAnchor.MiddleCenter;
            stylTekst.normal.textColor = Color.black;

            // Delikatna bia³a poœwiata pod czarnym tekstem, ¿eby by³ czytelny na ka¿dym tle
            stylTekstCien = new GUIStyle(stylTekst);
            stylTekstCien.normal.textColor = Color.white;
        }

        if (stylOstrzezenie == null)
        {
            stylOstrzezenie = new GUIStyle(GUI.skin.label);
            stylOstrzezenie.fontSize = 28;
            stylOstrzezenie.fontStyle = FontStyle.Bold;
            stylOstrzezenie.alignment = TextAnchor.UpperCenter;
            stylOstrzezenie.normal.textColor = new Color(0.2f, 0.85f, 1f);
        }

        if (stylGameOver == null)
        {
            stylGameOver = new GUIStyle(GUI.skin.label);
            stylGameOver.fontSize = 32;
            stylGameOver.fontStyle = FontStyle.Bold;
            stylGameOver.alignment = TextAnchor.MiddleCenter;
            stylGameOver.wordWrap = true;
            stylGameOver.normal.textColor = Color.white;
        }

        // Dó³ ekranu (œrodek): Czas i liczba kulek w jednej linii
        string dolnyNapis = $"Czas: {czasPrzetrwania:F1} s   |   Kule: {aktualnaLiczbaKulek} / {maksKulek}";
        Rect pozycjaDolna = new Rect(Screen.width / 2f - 350, Screen.height - 65, 700, 50);

        // Rysujemy bia³y obrys (przesuniêty o 2 piksele) i na nim czarny pogrubiony napis
        GUI.Label(new Rect(pozycjaDolna.x + 2, pozycjaDolna.y + 2, pozycjaDolna.width, pozycjaDolna.height), dolnyNapis, stylTekstCien);
        GUI.Label(pozycjaDolna, dolnyNapis, stylTekst);

        // Ostrze¿enie przed now¹ kulk¹ (góra ekranu)
        if (!czyKoniecGry && aktualnaLiczbaKulek < maksKulek && licznikDoKolejnej <= 1.5f)
        {
            GUI.Label(
                new Rect(Screen.width / 2f - 250, 25, 500, 50),
                $"UWAGA! Nowa kula za: {licznikDoKolejnej:F1} s",
                stylOstrzezenie
            );
        }

        // Powiêkszony, nieprzyciêty ekran koñcowy po zderzeniu
        if (czyKoniecGry)
        {
            GUI.Box(new Rect(Screen.width / 2f - 340, Screen.height / 2f - 170, 680, 340), "");

            string ocena = ObliczOcene(czasPrzetrwania);
            string komunikat = $"KONIEC GRY!\n\nCzas: {czasPrzetrwania:F1} s\nOcena: {ocena}\n\nWciœnij SPACJÊ lub LPM,\naby zagraæ ponownie";

            GUI.Label(
                new Rect(Screen.width / 2f - 320, Screen.height / 2f - 160, 640, 320),
                komunikat,
                stylGameOver
            );
        }
    }

}
