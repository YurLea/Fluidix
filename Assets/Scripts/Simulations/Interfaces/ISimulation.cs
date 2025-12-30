using UnityEngine;

namespace Simulations.Interfaces
{
    public interface ISimulation
    {
        public int GetParticleCount();
        public ComputeBuffer GetParticlePosition();
    }
}
