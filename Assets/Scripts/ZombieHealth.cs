using UnityEngine;

public class ZombieHealth : MonoBehaviour
{
    [SerializeField] private int maxHp = 100;

    private int      _currentHp;
    private Animator _animator;
    private bool     _isDead;

    void Start()
    {
        _currentHp = maxHp;
        _animator  = GetComponentInChildren<Animator>();
    }

    public void TakeDamage(int damage)
    {
        if (_isDead) return;

        _currentHp -= damage;
        Debug.Log($"[ZombieHealth] {gameObject.name} otrzymal {damage} dmg, HP: {_currentHp}/{maxHp}");

        if (_currentHp <= 0)
            Die();
    }

    void Die()
    {
        _isDead = true;

        // Uruchamia animacje smierci – w Animatorze dodaj parametr Trigger o nazwie "Die"
        if (_animator != null)
            _animator.SetTrigger("Die");

        // Wylacz kolizje zeby nie blokowaly i nie bylo kolejnych trafien
        foreach (var col in GetComponentsInChildren<Collider>())
            col.enabled = false;

        // Usun obiekt po czasie animacji smierci
        Destroy(gameObject, 5f);

        Debug.Log($"[ZombieHealth] {gameObject.name} zabil!");
    }
}
