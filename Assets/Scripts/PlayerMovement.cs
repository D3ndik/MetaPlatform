using System.Runtime.Serialization;
using UnityEngine;

public class PlayerMovement : MonoBehaviour {
    [SerializeField]private Rigidbody2D _rigidbody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start() {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update() {
        
    }
}
