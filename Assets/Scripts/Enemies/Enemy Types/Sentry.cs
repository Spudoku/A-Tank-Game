using UnityEngine;

public class Sentry : Enemy
{


    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (target != null)
        {
            // rotate towards target
            RotateTowards(target.transform);
            // if enemy is "close enough", fire
            if (true)
            {
                Attack();
            }
        }
        else
        {
            // rotate randomly
        }
    }

    protected void RotateTowards(Transform targetPos)
    {

    }

    protected override void Attack()
    {
        base.Attack();
    }
}
