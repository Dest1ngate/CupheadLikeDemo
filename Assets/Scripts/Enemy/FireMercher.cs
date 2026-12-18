using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireMercher : Enemy
{
    protected override void Run()
    {
        base.Run();
        anim.SetBool("isRun", isRun);
    }
    
}
