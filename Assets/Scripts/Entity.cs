using System.Collections;
using UnityEngine;

public abstract class Entity : MonoBehaviour, IDamageable
{
    [SerializeField] protected float health;
    [SerializeField] protected float invulnerableTime = 3f;
    private Coroutine invulnRoutine;
    [SerializeField] Material originalMat, flashMat;
    protected bool isInvulnerable
    {
        get {  return _isInvulnerable; }
        set
        {
            _isInvulnerable = value;
            if(value)
            {
                StartCoroutine(TriggerInvulnerabilityRoutine());
            }
        }
    }
    private bool _isInvulnerable;
    private IEnumerator TriggerInvulnerabilityRoutine()
    {
        GetComponent<MeshRenderer>().material = flashMat;
        yield return new WaitForSeconds(invulnerableTime);
        isInvulnerable = false;
        GetComponent<MeshRenderer>().material = originalMat;
    }

    public virtual void Damage(float damage)
    {
        if (isInvulnerable) return;
        health -= damage;
        Debug.Log($"OUCh Ive ({gameObject.name}) been hit: " + damage + " |my health rn: " + health);
        isInvulnerable=true;
    }
}
