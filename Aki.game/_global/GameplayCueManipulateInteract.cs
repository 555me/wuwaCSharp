using System;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class GameplayCueManipulateInteract : GameplayCueBase
{
	private GameplayCueHookCommonItem? HookItem;

	protected override void OnInit()
	{
	}

	protected override void OnTick(float delta)
	{
	}

	protected override void OnCreate()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Nullable targetPosition = GetTargetPosition();
		if (targetPosition.HasValue)
		{
			bool lineAttach = CueConfig.ParametersLength <= 0 || CueConfig.Parameters(0) == "0";
			HookItem = GameplayCueHookCommonItem.Spawn(ActorInternal, FNameUtil.GetDynamicFName(CueConfig.Socket).Value, targetPosition.Value, CueConfig.Resources(), lineAttach);
		}
	}

	protected override void OnDestroy()
	{
		if (HookItem != null)
		{
			HookItem.Destroy();
			HookItem = null;
		}
	}

	protected Nullable GetTargetPosition()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		CharacterManipulateInteractComponent? interactComponent = GetInteractComponent();
		if (interactComponent == null)
		{
			return null;
		}
		return interactComponent.GetTargetLocation().ToUeVector(false);
	}

	private CharacterManipulateInteractComponent? GetInteractComponent()
	{
		WorldEntity entity = EntityHandle.Entity;
		CharacterManipulateInteractComponent component = ((Entity)entity).GetComponent<CharacterManipulateInteractComponent>();
		if (component != null)
		{
			return component;
		}
		if (((Entity)entity).GetComponent<FollowShooterComponent>() != null)
		{
			EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			if (getCurrentEntity == null)
			{
				return null;
			}
			WorldEntity? entity2 = getCurrentEntity.Entity;
			if (entity2 == null)
			{
				return null;
			}
			return ((Entity)entity2).GetComponent<CharacterManipulateInteractComponent>();
		}
		return null;
	}
}
