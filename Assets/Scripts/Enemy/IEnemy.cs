using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IEnemy
{
    void Start();
    void Update();
    void AttackPlayer();
    void Move();
    void Die();
}
