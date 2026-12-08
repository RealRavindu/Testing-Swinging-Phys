using System.Collections;
using UnityEngine;

public abstract class Entity : MonoBehaviour, IDamageable
{
    [SerializeField] ParticleSystem _particleSystem;
    protected float health
    {
        get { return _health; }
        set
        {
            _health = value;
            if (_health < 0)
            {
                StartCoroutine(Die());
            }
        }
    }
    [SerializeField] private float _health;
    [SerializeField] protected float invulnerableTime = 3f, numOfFlashes = 10;
    private Coroutine invulnRoutine;
    [SerializeField] Material originalMat, flashMat, invisMat;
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
        for(int i=0; i< numOfFlashes; i++)
        {
            GetComponent<MeshRenderer>().material = flashMat;
            yield return new WaitForSeconds(invulnerableTime / (numOfFlashes*2));
            GetComponent<MeshRenderer>().material = originalMat;
            yield return new WaitForSeconds(invulnerableTime / (numOfFlashes*2));
        }
        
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
    private IEnumerator Die()
    {
        _particleSystem.Play();
        GetComponent<MeshRenderer>().material = invisMat;
        yield return new WaitForSeconds(1.5f);
        Destroy(gameObject);
    }
}
