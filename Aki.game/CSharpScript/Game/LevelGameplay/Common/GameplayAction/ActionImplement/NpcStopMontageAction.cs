using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Common.GameplayAction.ActionImplement;

public class NpcStopMontageAction : GameplayAction
{
	private EntityHandle? EntityHandle;

	private UAnimMontage? Montage;

	private float BlendOutTime;

	public void Init(EntityHandle entityHandle, UAnimMontage montage, float blendOutTime = 0.1f)
	{
		EntityHandle = entityHandle;
		Montage = montage;
		BlendOutTime = blendOutTime;
	}

	protected override void OnExecuteAction()
	{
		UAnimMontage montage = Montage;
		if (montage == null || !((UnrealObject)montage).IsValid())
		{
			FinishExecute();
			return;
		}
		EntityHandle entityHandle = EntityHandle;
		if (entityHandle == null || !entityHandle.IsInit)
		{
			FinishExecute();
			return;
		}
		BasePerformComponent component = ((Entity)entityHandle.Entity).GetComponent<BasePerformComponent>();
		if (component == null)
		{
			FinishExecute();
			return;
		}
		component.StopPerformMontage(EPerformMode.Action, new IStopMontageParam
		{
			Method = EStopMethod.BlendOut,
			Montage = montage,
			BlendOutTime = BlendOutTime
		});
	}

	protected override void OnInterruptAction()
	{
	}
}
