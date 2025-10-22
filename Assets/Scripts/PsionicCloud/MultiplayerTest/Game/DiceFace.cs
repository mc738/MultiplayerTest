using UnityEngine;

namespace DefaultNamespace
{
    public class DiceFace : MonoBehaviour
    {
        [SerializeField] public int value;


        public int GetValue()
        {
            return value;
        }
    }
}