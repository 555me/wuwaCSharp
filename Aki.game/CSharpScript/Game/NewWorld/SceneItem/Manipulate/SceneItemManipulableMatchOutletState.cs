using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

public class SceneItemManipulableMatchOutletState : SceneItemManipulableBaseState
{
	public SceneItemManipulableMatchOutletState(SceneItemManipulatableComponent SceneItem)
		: base(SceneItem)
	{
	}

	protected override void OnEnter()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		SceneItem.ClearCastDestroyTimer();
		SceneItem.TryAddTagById(GameplayTagDefine.EGameplayTagId["关卡.Common.属性.底座中"]);
		if (!FNameUtil.IsNothing(SceneItem.ManipulateBaseConfig.待机状态碰撞预设))
		{
			SceneItem.ActorComp.GetPrimitiveComponent().SetCollisionProfileName(SceneItem.ManipulateBaseConfig.待机状态碰撞预设, true);
		}
		SceneItem.IsCanBeHeld = true;
		OpenPhysicsSplit();
		PropComp.IsMoving = false;
		TryAttachToOutlet();
	}

	protected override void OnExit()
	{
		SceneItem.TryRemoveTagById(GameplayTagDefine.EGameplayTagId["关卡.Common.属性.底座中"]);
		ClosePhysicsSplit();
		PropComp.IsMoving = true;
		TryDetachFromOutlet();
	}

	private void TryAttachToOutlet()
	{
		SceneItemDynamicAttachTargetComponent component = ((EntityComponent)SceneItem).Entity.GetComponent<SceneItemDynamicAttachTargetComponent>();
		SceneItemOutletComponent activatedOutlet = SceneItem.ActivatedOutlet;
		if (component != null && activatedOutlet != null && activatedOutlet.GetIsNeedAttach())
		{
			Vector socketLocationOffset = activatedOutlet.GetSocketLocationOffset(((EntityComponent)SceneItem).Entity);
			Vector matchSequenceOffset = activatedOutlet.GetMatchSequenceOffset(((EntityComponent)SceneItem).Entity);
			SceneItemDynamicAttachTargetComponent.AttachParam attachParam = new SceneItemDynamicAttachTargetComponent.AttachParam();
			attachParam.PosAttachType = SceneItemDynamicAttachTargetComponent.EAttachType.UseZeroRelativeTransform;
			attachParam.PosAttachOffset = (IVector?)(object)socketLocationOffset.Addition(matchSequenceOffset, Vector.Create());
			attachParam.PosAbsolute = false;
			attachParam.RotAttachType = SceneItemDynamicAttachTargetComponent.EAttachType.UseZeroRelativeTransform;
			attachParam.RotAttachOffset = (IRotator?)(object)activatedOutlet.GetSocketRotatorOffset(((EntityComponent)SceneItem).Entity);
			attachParam.RotAbsolute = false;
			component.RegEntityTarget(((EntityComponent)activatedOutlet).Entity.GetComponent<CreatureDataComponent>().GetPbDataId(), activatedOutlet.GetSocketName(((EntityComponent)SceneItem).Entity), attachParam, "[MatchOutletState] TryAttachToOutlet");
		}
	}

	private void TryDetachFromOutlet()
	{
		((EntityComponent)SceneItem).Entity.GetComponent<SceneItemDynamicAttachTargetComponent>()?.UnRegTarget("[MatchOutletState] TryDetachFromOutlet");
	}
}
