using UnityEngine;
using UnityEngine.AI;

public class Enemy : Entity, IDamageable
{
    [SerializeField] float damage = 2;
    [SerializeField] float detectionRadius = 5;
    [SerializeField] float detectionPingTime = 0.5f;
    [SerializeField] LayerMask LM_Player;
    float timePassed;
    NavMeshAgent navAgent;
    private void Start()
    {
        navAgent = GetComponent<NavMeshAgent>();
    }
    private void Update()
    {
        timePassed += Time.deltaTime;
        if (timePassed > detectionPingTime)
        {
            Collider[] hits =
            Physics.OverlapSphere(transform.position, detectionRadius, LM_Player);
            if (hits.Length > 0) navAgent.SetDestination(hits[0].transform.position);
            timePassed = 0;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            collision.gameObject.GetComponent<IDamageable>()?.Damage(damage);
        }
    }

}
