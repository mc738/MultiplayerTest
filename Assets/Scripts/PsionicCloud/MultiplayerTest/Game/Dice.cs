using System;
using System.Linq;
using DefaultNamespace;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

public class Dice : NetworkBehaviour
{
    private int _value;
    private Action<int> _onRoll;

    [SerializeField] Rigidbody rb;

    [SerializeField] DiceFace[] face;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (rb.IsSleeping() && _value == 0)
        {
            _value =
                face.OrderByDescending(x => x.transform.position.y).First().GetValue();

            Debug.Log($"Dice roll is {_value}");

            _onRoll?.Invoke(_value);
            _onRoll = null;
        }
    }

    public void Roll(Vector3 pos, float torque, Action<int> onRoll)
    {
        _onRoll = onRoll;
        rb.AddForce((pos - transform.position).normalized * 10f, ForceMode.Impulse);
        //rb.AddForce(Vector3.forward * 10f, ForceMode.Impulse);
        rb.AddTorque(Random.insideUnitSphere * torque, ForceMode.Impulse);
    }
}