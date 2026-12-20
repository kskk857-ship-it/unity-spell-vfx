using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Caldera
{
    // Attach once to an enemy. Scene colliders are intentionally not required.
    [DisallowMultipleComponent]
    [AddComponentMenu("Effects/Caldera Burn Target")]
    public sealed class CalderaBurnTarget : MonoBehaviour
    {
        public Transform feet;
        [Tooltip("Disable to forward damage through On Burn without maintaining separate hit points.")]
        public bool useLocalHealth = true;
        [Min(0)] public float health = 100;
        public UnityEvent<float> onBurn = new UnityEvent<float>();
        public UnityEvent onDepleted = new UnityEvent();

        static readonly HashSet<CalderaBurnTarget> Active = new HashSet<CalderaBurnTarget>();
        void OnEnable() { Active.Add(this); }
        void OnDisable() { Active.Remove(this); }

        internal static void Snapshot(List<CalderaBurnTarget> buffer)
        {
            buffer.Clear();
            foreach(var target in Active)
                if(target && target.isActiveAndEnabled) buffer.Add(target);
        }

        internal Vector3 Point => feet ? feet.position : transform.position;

        internal void Receive(float amount)
        {
            if(amount<=0 || !isActiveAndEnabled || (useLocalHealth && health<=0)) return;
            bool depleted=false;
            if(useLocalHealth)
            {
                health=Mathf.Max(0,health-amount);
                depleted=health<=0;
            }
            onBurn.Invoke(amount);
            if(depleted && this) onDepleted.Invoke();
        }
    }
}
