using UnityEngine;

public class SpeedPickup : MonoBehaviour
{
    [Header("Tip modifikatora")]
    public bool isSpeedBoost = true;   // true = ubrzanje, false = usporavanje

    [Header("Efekat brzine")]
    public float speedMultiplier = 1.5f;  // koliko menja brzinu
    public float duration = 5f;            // koliko sekundi traje efekat

    [Header("Idle animacija")]
    public float bobHeight = 0.3f;       // visina pomeranja gore-dole
    public float bobSpeed = 2f;          // brzina pomeranja
    public float rotationSpeed = 90f;    // stepeni rotacije u sekundi

    [Header("Vizuelni efekat")]
    public ParticleSystem collectEffect;

    [Header("Zvuk")]
    public AudioClip collectSound;

    private Vector3 startPosition;
    private bool isCollected = false;

    void Start()
    {
        // Pamtimo pocetnu poziciju za bob animaciju
        startPosition = transform.position;
    }

    void Update()
    {
        if (isCollected) return;

        // Rotacija oko Y ose
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);

        // Bob animacija gore-dole koristeci sinus funkciju
        float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    // Poziva se automatski kad karakter ude u trigger collider
    void OnTriggerEnter(Collider other)
    {
        // Proveravamo da li je karakter taj koji je usao
        if (other.CompareTag("Player") && !isCollected)
        {
            isCollected = true;

            // Trazimo PlayerController na karakteru i primenjujemo efekat
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.ApplySpeedModifier(speedMultiplier, duration, isSpeedBoost);
            }

            // Pustamo particle efekat
            if (collectEffect != null)
                collectEffect.Play();

            // Pustamo zvuk sakupljanja
            if (collectSound != null)
                AudioSource.PlayClipAtPoint(collectSound, transform.position);

            // Sakrivamo objekat (ali ne brisemo odmah zbog particle efekta)
            GetComponent<MeshRenderer>().enabled = false;
            GetComponent<Collider>().enabled = false;

            // Brisemo objekat nakon sto se particle zavrsi
            Destroy(gameObject, 2f);
        }
    }
}