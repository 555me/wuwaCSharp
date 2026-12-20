using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.LevelGamePlay.Jellyfish.FollowShooter;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Jellyfish;

namespace Aki.Game.NewWorld.Character.Common.Component.Abilities.Follow.Jellyfish;

public class JellyfishChangeVisionBtnViewAbility : LevelEntityAbilityBase
{
	private int? AppliedInteractTagId;

	public override bool NeedTickInternal => true;

	public JellyfishChangeVisionBtnViewAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override bool OnAddAbility(Entity entity)
	{
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return false;
		}
		component.AddTag(JellyfishFollowDefine.FOLLOW_TAG_ID);
		return true;
	}

	public override bool ShouldActivate(Entity entity)
	{
		return JellyfishFollowShooterController.Instance.HasBestInteractPoint();
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return !JellyfishFollowShooterController.Instance.HasBestInteractPoint();
	}

	public override void OnActivated(Entity entity)
	{
		SyncInteractTag(entity, JellyfishFollowShooterController.Instance.GetBestInteractTagId());
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		SyncInteractTag(entity, JellyfishFollowShooterController.Instance.GetBestInteractTagId());
	}

	public override void OnDeactivated(Entity entity)
	{
		SyncInteractTag(entity, null);
	}

	public override void OnDestroy(Entity entity)
	{
		SyncInteractTag(entity, null);
	}

	private void SyncInteractTag(Entity entity, int? desiredTagId)
	{
		if (AppliedInteractTagId == desiredTagId)
		{
			return;
		}
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		if (component != null)
		{
			if (AppliedInteractTagId.HasValue)
			{
				component.RemoveTag(AppliedInteractTagId.Value);
			}
			if (desiredTagId.HasValue)
			{
				component.RemoveTag(JellyfishFollowDefine.FOLLOW_TAG_ID);
				component.AddTag(desiredTagId.Value);
			}
			else
			{
				component.AddTag(JellyfishFollowDefine.FOLLOW_TAG_ID);
			}
			AppliedInteractTagId = desiredTagId;
		}
	}
}
