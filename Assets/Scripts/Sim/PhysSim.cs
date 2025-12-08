using UnityEngine;
using System.Linq;
public class PhysSim : MonoBehaviour
{
    public void Start()
    {
        Physics.simulationMode = SimulationMode.Script;
    }
    public int maxInteration = 1000;
    SimulatedBody[] simulatedBodies;
    [ContextMenu("Run Simulation")]
    public void RunSimulation()
    {
        simulatedBodies = FindObjectsByType<Rigidbody>(FindObjectsSortMode.None).Select(rb => new SimulatedBody(rb, rb.transform.IsChildOf(transform))).ToArray();

        Physics.simulationMode = SimulationMode.Script;
        for (int i = 0; i < maxInteration; i++)
        {
            Physics.Simulate(Time.fixedDeltaTime);
            if (simulatedBodies.All(body => body.rigidbody.IsSleeping() || !body.isChild))
            {
                print(i);
                break;
            }
        }
        Physics.simulationMode = SimulationMode.FixedUpdate;
        foreach (SimulatedBody body in simulatedBodies)
        {
            if (!body.isChild)
            {
                body.Reset();
            }
        }
    }
    [ContextMenu("Reset")]
    public void ResetAllBodies()
    {
        if (simulatedBodies != null)
        {
            foreach (SimulatedBody body in simulatedBodies)
            {
                body.Reset();
            }
        }
    }

    struct SimulatedBody
    {
        public readonly Rigidbody rigidbody;
        public readonly bool isChild;
        readonly Vector3 originalPosition; 
        readonly Quaternion originalRotation;
        readonly Transform transform;

        public SimulatedBody(Rigidbody rigidbody, bool isChild) : this()
        {
            this.rigidbody = rigidbody;
            this.isChild = isChild;
            transform = rigidbody.transform;
            originalPosition = rigidbody.position;
            originalRotation = rigidbody.rotation;
        }
        public void Reset()
        {
            transform.position = originalPosition;
            transform.rotation = originalRotation;
            if(rigidbody != null)
            {
                rigidbody.angularVelocity = Vector3.zero;
                rigidbody.linearVelocity = Vector3.zero;
            }
        }
    }
}
