using UnityEngine;

public class SterowanieGracza : MonoBehaviour {
    public float czuloscMyszki = 0.8f;    // Jak szybko kulka reaguje na ruch myszk¹
    public float predkoscGlebi = 16f;      // Prêdkoœæ przód/ty³ (LPM / Spacja / PPM / Shift)
    public float plynnoscRuchu = 25f;      // P³ynnoœæ doganiania celu przez fizykê

    private Rigidbody rb;
    private Vector3 celPozycji;
    private float czasOdStartu = 0f;
    private Texture2D niewidzialnyKursor;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Tworzymy pust¹, w 100% przezroczyst¹ teksturê kursora
        niewidzialnyKursor = new Texture2D(1, 1);
        niewidzialnyKursor.SetPixel(0, 0, Color.clear);
        niewidzialnyKursor.Apply();

        // Wymuszamy pozycjê startow¹ idealnie w centrum (0, 0, 0)
        transform.position = Vector3.zero;
        celPozycji = Vector3.zero;
        rb.position = Vector3.zero;
        rb.linearVelocity = Vector3.zero;

        ZablokujKursor();
    }

    void ZablokujKursor()
    {
        Cursor.SetCursor(niewidzialnyKursor, Vector2.zero, CursorMode.Auto);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnApplicationFocus(bool maFokus)
    {
        if (maFokus)
        {
            ZablokujKursor();
        }
    }

    void Update()
    {
        czasOdStartu += Time.deltaTime;

        if (czasOdStartu < 0.15f)
        {
            transform.position = Vector3.zero;
            celPozycji = Vector3.zero;
            ZablokujKursor();
            return;
        }

        if (Cursor.lockState != CursorLockMode.Locked || Cursor.visible)
        {
            ZablokujKursor();
        }

        float ruchMyszX = Input.GetAxisRaw("Mouse X") * czuloscMyszki;
        float ruchMyszY = Input.GetAxisRaw("Mouse Y") * czuloscMyszki;

        float ruchZ = 0f;
        if (Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space))
        {
            ruchZ = predkoscGlebi * Time.deltaTime;
        }
        else if (Input.GetMouseButton(1) || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            ruchZ = -predkoscGlebi * Time.deltaTime;
        }

        celPozycji.x = Mathf.Clamp(celPozycji.x + ruchMyszX, -8.8f, 8.8f);
        celPozycji.y = Mathf.Clamp(celPozycji.y + ruchMyszY, -8.8f, 8.8f);
        celPozycji.z = Mathf.Clamp(celPozycji.z + ruchZ, -8.8f, 8.8f);

        // Wyjœcie z gry pod klawiszem ESC (przywraca normalny kursor)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }

    void FixedUpdate()
    {
        if (czasOdStartu < 0.15f)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        Vector3 wymaganaPredkosc = (celPozycji - transform.position) * plynnoscRuchu;
        rb.linearVelocity = wymaganaPredkosc;
    }
}
