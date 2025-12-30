using Simulations.Interfaces;
using UnityEngine;

namespace Simulations.MatthiasMullerSPH
{

    public class MatthiasMullerSPH : MonoBehaviour, ISimulation
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        public int GetParticleCount()
        {
            return 0;
        }

        public ComputeBuffer GetParticlePosition()
        {
            return null;
        }
    }
}
