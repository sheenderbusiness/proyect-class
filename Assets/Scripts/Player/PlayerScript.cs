using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class PlayerScript : MonoBehaviour
{
    public float velocidad = 2.5f;
    public float sensibilidad = 0.05f;
    public Transform camara;
    public Transform spawn;

    Rigidbody rb;
    float rotX, rotY;
    float alturaOjos;
    Vector3 direccion;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        var col = GetComponent<CapsuleCollider>();

        var cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        float alturaPies = transform.position.y - col.bounds.min.y;
        alturaOjos = col.bounds.max.y - 0.15f - transform.position.y;

        // Buscar el spawn
        if (spawn == null)
        {
            var obj = GameObject.Find("Spawn");
            if (obj != null) spawn = obj.transform;
        }

        if (spawn != null)
        {
            transform.SetParent(null);
            transform.position = spawn.position + Vector3.up * alturaPies;
            rotY = spawn.eulerAngles.y;
            Debug.Log("Jugador colocado en el spawn: " + spawn.position);
        }
        else
        {
            rotY = transform.eulerAngles.y;
            Debug.LogWarning("No encuentro ningún objeto llamado 'Spawn'");
        }
        transform.rotation = Quaternion.identity;
        Physics.SyncTransforms();

        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        if (camara == null) camara = Camera.main.transform;
        camara.SetParent(null);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Mouse.current == null || Keyboard.current == null) return;

        Vector2 raton = Mouse.current.delta.ReadValue() * sensibilidad;
        rotY += raton.x;
        rotX = Mathf.Clamp(rotX - raton.y, -80f, 80f);

        var k = Keyboard.current;
        float x = (k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0);
        float z = (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0);
        direccion = Quaternion.Euler(0f, rotY, 0f) * new Vector3(x, 0f, z).normalized;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = direccion * velocidad;
    }

    void LateUpdate()
    {
        camara.position = transform.position + Vector3.up * alturaOjos;
        camara.rotation = Quaternion.Euler(rotX, rotY, 0f);
    }
}
