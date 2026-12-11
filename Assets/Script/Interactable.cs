    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Events;

    public class Interactable : MonoBehaviour
    {
        public static readonly List<Interactable> All = new List<Interactable>();

        public Transform iconPoint;
        public float range = 6f;
        public UnityEvent onInteract;

        public Vector3 Point => iconPoint ? iconPoint.position : transform.position;

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        public void Interact() => onInteract.Invoke();

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(Point, range);
        }
    }