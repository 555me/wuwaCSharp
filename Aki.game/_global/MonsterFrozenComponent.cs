using CSharpScript.Game.NewWorld.Pawn.Component;

public class MonsterFrozenComponent : BaseFrozenComponent
{
	protected int? FrozenHandle;

	protected int FrozenCueHandle;

	protected bool IsFrozenInternal;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool IsFrozen()
	{
		return IsFrozenInternal;
	}

	protected override void SetFrozen(bool bFrozen)
	{
		if (IsFrozenInternal == bFrozen)
		{
			return;
		}
		IsFrozenInternal = bFrozen;
		PawnTimeScaleComponent component = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>();
		CharacterGameplayCueComponent cueComponent = ((EntityComponent)this).Entity.GetComponent<CharacterGameplayCueComponent>();
		TagContainer tagContainer = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>()?.TagContainer;
		if (bFrozen)
		{
			FrozenHandle = FrozenHandle ?? component?.SetTimeScale(int.MaxValue, 0f, null, float.PositiveInfinity, ETimeScaleSourceType.Buff);
			if (FrozenCueHandle == 0)
			{
				FrozenCueHandle = cueComponent?.AddCue(1003L) ?? 0;
			}
			if (tagContainer != null)
			{
				tagContainer.AddExactTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["Damage.Frozen"]);
				tagContainer.AddExactTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.霸体"]);
			}
			return;
		}
		if (FrozenHandle.HasValue)
		{
			component?.RemoveTimeScale(FrozenHandle.Value);
			FrozenHandle = null;
		}
		cueComponent?.RemoveCueByHandle(FrozenCueHandle);
		FrozenCueHandle = cueComponent?.AddCue(100302L, new GameplayCueParam
		{
			EndCallback = () =>
			{
				cueComponent?.RemoveCueByHandle(FrozenCueHandle);
				FrozenCueHandle = 0;
			}
		}) ?? 0;
		if (tagContainer != null)
		{
			tagContainer.RemoveTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["Damage.Frozen"]);
			tagContainer.RemoveTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.霸体"]);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		MonsterFrozenComponent monsterFrozenComponent = (MonsterFrozenComponent)(object)componentTemplate;
		FrozenHandle = monsterFrozenComponent.FrozenHandle;
		FrozenCueHandle = monsterFrozenComponent.FrozenCueHandle;
		IsFrozenInternal = monsterFrozenComponent.IsFrozenInternal;
		return true;
	}
}
