using UnityEngine;

public class RuchPrzeciwnika : MonoBehaviour {
    public float predkosc = 12f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Vector3 losowyKierunek = Random.onUnitSphere;
        rb.linearVelocity = losowyKierunek * predkosc;
    }

    void FixedUpdate()
    {
        if (rb.linearVelocity.magnitude > 0.01f)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * predkosc;
        }
    }

    void OnCollisionEnter(Collision kolizja)
    {
        if (kolizja.gameObject.name == "Gracz")
        {
            if (MenedzerDzwiekow.Instancja != null)
                MenedzerDzwiekow.Instancja.GrajPrzegrana();

            SpawnerPrzeciwnikow spawner = FindFirstObjectByType<SpawnerPrzeciwnikow>();
            if (spawner != null)
            {
                spawner.ZakonczGre();
            }
        }
        else
        {
            // DŸwiêk odbicia od œciany lub innej kulki
            if (MenedzerDzwiekow.Instancja != null)
                MenedzerDzwiekow.Instancja.GrajOdbicie();
        }
    }
}
