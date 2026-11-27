using UnityEngine;

public abstract class CreatureState 
{
    protected readonly Creature creature;   
    protected CreatureState(Creature creature)
    {
        this.creature = creature;
    }
    public abstract Creature.State Id { get; }  //TODO: ID1 Maybe move the enum to this class?

    public virtual void Enter() { }
    public virtual void Exit() { }
    public abstract void Tick();


}
