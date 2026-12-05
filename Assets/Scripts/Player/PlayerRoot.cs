using UnityEngine;

public class PlayerRoot : MonoBehaviour
{
    public static PlayerRoot Instance { get; private set; }
    private CharacterController cc;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        cc = GetComponent<CharacterController>();
    }

    public void Teleport(Vector3 pos, Quaternion rot)
    {
        if (cc != null) cc.enabled = false;
        transform.position = pos;
        transform.rotation = rot;
        if (cc != null) cc.enabled = true;
    }
}