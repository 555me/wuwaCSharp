using System;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.NewWorld.Player.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.Module.SkillButtonUi;

namespace Aki.Game.NewWorld.Player.Ability;

public class PlayerSceneInteractTagAbility : LevelEntityAbilityBase
{
	private int? AppliedTagId;

	public override bool NeedTickInternal => true;

	public PlayerSceneInteractTagAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override bool ShouldActivate(Entity entity)
	{
		return GetBestInteractTagId(entity).HasValue;
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return !GetBestInteractTagId(entity).HasValue;
	}

	public override void OnActivated(Entity entity)
	{
		SyncTag(entity, GetBestInteractTagId(entity));
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		SyncTag(entity, GetBestInteractTagId(entity));
	}

	public override void OnDeactivated(Entity entity)
	{
		SyncTag(entity, null);
	}

	public override void OnDestroy(Entity entity)
	{
		SyncTag(entity, null);
	}

	private int? GetBestInteractTagId(Entity entity)
	{
		ISceneInteractPoint sceneInteractPoint = entity.GetComponent<PlayerSceneInteractComponent>()?.GetBestInteractPoint();
		if (sceneInteractPoint == null || !ImplementsSceneInteractTag(sceneInteractPoint))
		{
			return null;
		}
		return (sceneInteractPoint as ISceneInteractTag).GetInteractTagId();
	}

	private void SyncTag(Entity entity, int? desiredTagId)
	{
		if (AppliedTagId == desiredTagId)
		{
			return;
		}
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PlayerEntityId", ((ObjectBase)entity).Id);
			buffer[1] = ("AppliedTagId", AppliedTagId);
			buffer[2] = ("DesiredTagId", desiredTagId);
			instance.Error((ELogModule)29, (ELogAuthor)80, "[场景交互Tag] 玩家实体缺少BaseTagComponent", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
		buffer2[0] = ("PlayerEntityId", ((ObjectBase)entity).Id);
		buffer2[1] = ("TagComponentType", ((object)component).GetType().Name);
		buffer2[2] = ("CurrentRoleEntityId", getCurrentEntity?.Id);
		buffer2[3] = ("AppliedTagId", AppliedTagId);
		buffer2[4] = ("DesiredTagId", desiredTagId);
		instance2.Info((ELogModule)29, (ELogAuthor)80, "[场景交互Tag] 玩家实体开始切换交互Tag", (ReadOnlySpan<(string, object)>)buffer2);
		if (AppliedTagId.HasValue)
		{
			component.RemoveTag(AppliedTagId);
		}
		if (desiredTagId.HasValue)
		{
			component.AddTag(desiredTagId);
		}
		AppliedTagId = desiredTagId;
		EventSystem.Instance.Emit(EEventName.OnSkillButtonSkillIdRefresh, ESkillButtonType.幻象1);
	}

	private static bool ImplementsSceneInteractTag(ISceneInteractPoint point)
	{
		return point is ISceneInteractTag;
	}
}
