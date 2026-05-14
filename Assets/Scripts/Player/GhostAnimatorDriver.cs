using UnityEngine;

[RequireComponent(typeof(Animator))]
public class GhostAnimatorDriver : MonoBehaviour
{
    public string speedParam = "Speed";
    public string attackTrigger = "Attack";
    public GhostController controller;

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        if (controller == null)
        {
            controller = GetComponent<GhostController>();
        }
    }

    private void Update()
    {
        if (controller == null)
        {
            return;
        }

        float speed01 = controller.GetNormalizedSpeed();
        animator.SetFloat(speedParam, speed01);
    }

    public void TriggerAttack()
    {
        animator.SetTrigger(attackTrigger);
    }
}
