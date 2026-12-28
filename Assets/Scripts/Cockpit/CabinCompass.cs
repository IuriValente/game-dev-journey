using UnityEngine;
using Aviao.Flight;

namespace Aviao.Cockpit
{
    /// <summary>Agulha da bussola: aponta sempre para o norte (+Z do mapa).</summary>
    public class CabinCompass : MonoBehaviour
    {
        AircraftController _ac;

        void Start() { _ac = GetComponentInParent<AircraftController>(); }

        void Update()
        {
            if (_ac != null) transform.localRotation = Quaternion.Euler(0f, 0f, _ac.transform.eulerAngles.y);
        }
    }
}
