using UnityEngine;

public class WskaznikiPozycji : MonoBehaviour {
    public Color kolorZnacznika = Color.red;
    [Range(0.05f, 1f)]
    public float przezroczystosc = 1f; // 1 = pe³ny kolor, 0.25 = delikatny pó³przezroczysty cieñ
    public float skalaZnacznika = 1f;  // Pozwala te¿ zmniejszyæ same kó³ka wrogów (np. 0.7)

    private GameObject znakPodloga;
    private GameObject znakSufit;
    private GameObject znakLewa;
    private GameObject znakPrawa;
    private GameObject znakTyl;
    private float granicaSciany = 9.48f;

    void Start()
    {
        float srednica = transform.localScale.x * skalaZnacznika;

        znakPodloga = StworzKrazek("Znak_Podloga", new Vector3(srednica, 0.02f, srednica));
        znakSufit = StworzKrazek("Znak_Sufit", new Vector3(srednica, 0.02f, srednica));
        znakLewa = StworzKrazek("Znak_Lewa", new Vector3(0.02f, srednica, srednica));
        znakPrawa = StworzKrazek("Znak_Prawa", new Vector3(0.02f, srednica, srednica));
        znakTyl = StworzKrazek("Znak_Tyl", new Vector3(srednica, srednica, 0.02f));
    }

    GameObject StworzKrazek(string nazwa, Vector3 skala)
    {
        GameObject krazek = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        krazek.name = nazwa;
        Destroy(krazek.GetComponent<Collider>());
        krazek.transform.localScale = skala;

        Renderer rend = krazek.GetComponent<Renderer>();
        Material mat = rend.material;

        Color finalnyKolor = kolorZnacznika;
        finalnyKolor.a = przezroczystosc;

        // Jeœli przezroczystoœæ jest mniejsza ni¿ 1, prze³¹czamy shader Unity 6 (URP) w tryb Transparent
        if (przezroczystosc < 0.99f)
        {
            mat.SetFloat("_Surface", 1f); // 1 = Transparent
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 3000;
        }

        mat.color = finalnyKolor;
        return krazek;
    }

    void LateUpdate()
    {
        Vector3 pos = transform.position;

        if (znakPodloga != null) znakPodloga.transform.position = new Vector3(pos.x, -granicaSciany, pos.z);
        if (znakSufit != null) znakSufit.transform.position = new Vector3(pos.x, granicaSciany, pos.z);
        if (znakLewa != null) znakLewa.transform.position = new Vector3(-granicaSciany, pos.y, pos.z);
        if (znakPrawa != null) znakPrawa.transform.position = new Vector3(granicaSciany, pos.y, pos.z);
        if (znakTyl != null) znakTyl.transform.position = new Vector3(pos.x, pos.y, granicaSciany);
    }

    void OnDestroy()
    {
        if (znakPodloga != null) Destroy(znakPodloga);
        if (znakSufit != null) Destroy(znakSufit);
        if (znakLewa != null) Destroy(znakLewa);
        if (znakPrawa != null) Destroy(znakPrawa);
        if (znakTyl != null) Destroy(znakTyl);
    }
}
