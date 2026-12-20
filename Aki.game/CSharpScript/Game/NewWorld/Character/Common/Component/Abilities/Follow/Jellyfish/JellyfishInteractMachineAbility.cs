using System;
using Aki.Protocol;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.LevelGamePlay.Jellyfish.FollowShooter;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Jellyfish;

public class JellyfishInteractMachineAbility : LevelEntityAbilityBase
{
	public JellyfishInteractMachineAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override bool ShouldActivate(Entity entity)
	{
		return IsInInteract(entity);
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return !IsInInteract(entity);
	}

	public override void OnActivated(Entity entity)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)entity).Id, "TargetEntityId");
		if (!entityIdByEntity.HasValue || entityIdByEntity.GetValueOrDefault() <= 0)
		{
			LogMessage(entity, "目标实体不存在");
			return;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityIdByEntity.Value);
		if (entityById != null)
		{
			WorldEntity? entity2 = entityById.Entity;
			if (((entity2 != null) ? new bool?(((ObjectBase)entity2).Valid) : ((bool?)null)) == true && entityById.CreatureDataId != 0L)
			{
				JellyfishFollowShooterController instance = JellyfishFollowShooterController.Instance;
				instance.AttachToInteractTarget(entity, (Entity)(object)entityById.Entity);
				UniTaskExtensions.Forget<bool>(instance.RequestInteractPointEvent(entityById.CreatureDataId, (FollowShooterInteractPointEventType)0));
				instance.StopListenInteractTargetRemoved(((ObjectBase)entity).Id);
				instance.ResetJellyfishRotation(entity);
				return;
			}
		}
		LogMessage(entity, "目标实体CreatureDataId不存在", entityIdByEntity.Value);
	}

	public override void OnDeactivated(Entity entity)
	{
	}

	private bool IsInInteract(Entity entity)
	{
		return BlackboardController.Instance.GetBooleanValueByEntity(((ObjectBase)entity).Id, "IsInInteract") == true;
	}

	private void LogMessage(Entity entity, string reason, int? targetEntityId = null)
	{
		Log instance = Log.Instance;
		string text = "[JellyfishInteractMachineAbility] " + reason;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)entity).Id);
		buffer[1] = ("TargetEntityId", targetEntityId);
		instance.Error((ELogModule)48, (ELogAuthor)10, text, (ReadOnlySpan<(string, object)>)buffer);
	}
}
