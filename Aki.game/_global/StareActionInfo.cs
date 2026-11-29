using UnrealEngine;

public class StareActionInfo
{
	public bool IsDirty;

	public Vector TargetLocation = Vector.Create();

	public BaseActorComponent? TargetItem;

	public AActor? TargetActor;

	public void ClearInfo()
	{
		TargetLocation.Reset();
		TargetItem = null;
		TargetActor = null;
	}

	public bool IsValid()
	{
		if (!TargetLocation.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
		{
			return true;
		}
		if (TargetItem != null)
		{
			return ((EntityComponent)TargetItem).Valid;
		}
		if (TargetActor != null)
		{
			return ((UnrealObject)TargetActor).IsValid();
		}
		return false;
	}
}
