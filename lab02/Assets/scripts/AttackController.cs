using UnityEngine;
using Vuforia;

public class ProximityAttack : MonoBehaviour
{
    public ObserverBehaviour targetA;
    public ObserverBehaviour targetB;
    public Animator animatorA;
    public Animator animatorB;

    public float attackDistance = 0.25f;

    void Update()
    {
        if (targetA == null || targetB == null) return;

        if (!IsTracked(targetA.TargetStatus) || !IsTracked(targetB.TargetStatus))
        {
            SetAttack(false);
            return;
        }

        float d = Vector3.Distance(targetA.transform.position, targetB.transform.position);
        Debug.Log($"[Proximity] dist = {d:F3} m");

        bool attack = d <= attackDistance;
        SetAttack(attack);
    }

    bool IsTracked(TargetStatus s)
    {
        return s.Status == Status.TRACKED || s.Status == Status.EXTENDED_TRACKED;
    }

    void SetAttack(bool on)
    {
       animatorA.SetBool("isAttacking", on);
       animatorB.SetBool("isAttacking", on);
    }
}
