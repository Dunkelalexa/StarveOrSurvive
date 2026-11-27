using System;
using UnityEngine;

public class WanderState : CreatureState
{
    private float nextwanderTime;
    public WanderState(Creature creature) : base(creature) { }          //is empty cuz creature needs a wander constructor to be able to call the base creature

    public override Creature.State Id => Creature.State.IdleWander;  //TODO: ID1

    public override void Enter()
    {
        creature.ApplyTint(creature.Species.IdleTint);
        PickNewDestination();
    }

    private void PickNewDestination()
    {
        
    }

    public override void Tick()
    {
        if (creature.IsHungry && creature.) { }
    }
}
