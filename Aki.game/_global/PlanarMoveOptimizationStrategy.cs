public class PlanarMoveOptimizationStrategy : BaseOptimizationStrategy
{
	public override bool NeedEntityInOutRangeLocalInternal => true;

	protected override void OnEntityInOutRangeLocal(bool isEnter, EntityHandle handle)
	{
		if (handle != null && handle.Valid)
		{
			CharacterMoveComponent component = ((Entity)handle.Entity).GetComponent<CharacterMoveComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				component.SetKuroPlanarPhysWalking(isEnter);
				component.SetKuroAsyncRootMotion(isEnter);
			}
		}
	}
}
