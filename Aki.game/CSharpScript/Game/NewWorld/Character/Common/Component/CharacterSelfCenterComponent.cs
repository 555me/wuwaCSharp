using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Utils;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class CharacterSelfCenterComponent : EntityComponent
{
	private const int DEFAULT_BE_HIT_SELF_CENTER_DURATION = 200;

	private CreatureDataComponent? CreatureDataComp;

	private CharacterActorComponent? ActorComp;

	private CharacterTimeScaleComponent? TimeScaleComp;

	private BaseFrozenComponent? FrozenComp;

	private CharacterFollowComponent? FollowComp;

	private PawnTimeScaleComponent? PawnTimeScaleComp;

	private HashSet<int>? EffectHandleSet;

	private HashSet<int>? ToRemoveEffectHandleSet;

	private float SelfCenterTimeDilationInternal = 1f;

	private bool WithFollow;

	private TimerHandle? TimerHandle;

	private int SelfCenteredTimeScaleId;

	private int SelfBeHitTimeScaleId;

	private bool Inited;

	public float SelfCenterTimeDilation => SelfCenterTimeDilationInternal;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	private void OnCharacterSetMaster(int masterId)
	{
		CharacterSelfCenterComponent component = EntitySystem.Instance.GetComponent<CharacterSelfCenterComponent>(masterId);
		if (component != null && component.WithFollow)
		{
			float timeDilation = component.TimeScaleComp?.GetForeverTimeScale(component.SelfCenteredTimeScaleId) ?? 1f;
			SetSelfCenterTimeDilation(timeDilation);
		}
	}

	private void OnRoleGoDownFinish()
	{
		ClearEffect();
	}

	protected override bool OnStart()
	{
		Inited = true;
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		TimeScaleComp = ((EntityComponent)this).Entity.GetComponent<CharacterTimeScaleComponent>();
		FollowComp = ((EntityComponent)this).Entity.GetComponent<CharacterFollowComponent>();
		FrozenComp = ((EntityComponent)this).Entity.GetComponent<BaseFrozenComponent>();
		PawnTimeScaleComp = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>();
		EffectHandleSet = new HashSet<int>();
		ToRemoveEffectHandleSet = new HashSet<int>();
		CharacterModel instance = CharacterModel.Instance;
		if (instance != null && instance.EnabledSelfCentered && CharacterModel.Instance.SelfCenteredMode == ESelfCenteredMode.Skill)
		{
			InitEntityBornDilation(CharacterModel.Instance.SelfCenteredMode, CharacterModel.Instance.SelfCenteredTimeDilation);
		}
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnCharacterSetMaster, (Delegate)new Action<int>(OnCharacterSetMaster));
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoDownFinish, OnRoleGoDownFinish);
		EventSystem.Instance.Add(EEventName.OnSwitchSelfCenteredMode, (Delegate)new Action<ESelfCenteredMode, float>(InitEntityBornDilation));
		return true;
	}

	protected override bool OnEnd()
	{
		ClearEffect();
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnCharacterSetMaster, (Delegate)new Action<int>(OnCharacterSetMaster));
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoDownFinish, OnRoleGoDownFinish);
		EventSystem.Instance.Remove(EEventName.OnSwitchSelfCenteredMode, (Delegate)new Action<ESelfCenteredMode, float>(InitEntityBornDilation));
		return true;
	}

	protected void InitEntityBornDilation(ESelfCenteredMode selfCenteredMode, float globalTimeDilation)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if ((int)ActorComp.CreatureData.GetEntityType() == 2)
		{
			float buffBaseForeverTimeScale = 0f;
			if (selfCenteredMode == ESelfCenteredMode.Skill)
			{
				buffBaseForeverTimeScale = (MathUtils.Instance.IsNearlyEqual((double)globalTimeDilation, 1.0, (double?)null) ? 0f : ConfigCommonParamById.GetFloatConfig("MonsterSlowTimeDilation").GetValueOrDefault());
			}
			FrozenComp?.SetBuffBaseForeverTimeScale(buffBaseForeverTimeScale);
		}
	}

	public void SetSelfCenterTimeDilation(float timeDilation, bool withFollow = true)
	{
		SelfCenterTimeDilationInternal = timeDilation;
		if (SelfCenteredTimeScaleId > 0)
		{
			TimeScaleComp?.RemoveForeverTimeScale(SelfCenteredTimeScaleId);
		}
		SelfCenteredTimeScaleId = TimeScaleComp?.SetForeverTimeScale(ETimeScaleSourceType.SelfCentered, timeDilation, 0, refreshImmediately: true) ?? 0;
		if (withFollow)
		{
			List<int> list = FollowComp?.AttributeSharerIds;
			if (list != null)
			{
				foreach (int item in list)
				{
					EntitySystem.Instance.GetComponent<CharacterSelfCenterComponent>(item)?.SetSelfCenterTimeDilation(timeDilation, withFollow);
				}
			}
			IList<long> customServerEntityIds = CreatureDataComp.CustomServerEntityIds;
			if (customServerEntityIds.Count > 0)
			{
				foreach (long item2 in customServerEntityIds)
				{
					EntitySystem.Instance.GetComponent<CharacterSelfCenterComponent>(CreatureModel.Instance.GetEntityId(item2))?.SetSelfCenterTimeDilation(timeDilation, withFollow);
				}
			}
		}
		WithFollow = !MathUtils.Instance.IsNearlyEqual((double)timeDilation, 1.0, (double?)null) & withFollow;
	}

	public void SetSelfBeHitTimeDilation(float timeDilation)
	{
		if (SelfBeHitTimeScaleId > 0)
		{
			TimeScaleComp?.RemoveForeverTimeScale(SelfBeHitTimeScaleId);
		}
		SelfBeHitTimeScaleId = TimeScaleComp?.SetForeverTimeScale(ETimeScaleSourceType.SelfBeHit, timeDilation) ?? 0;
	}

	public void RemoveSelfBeHitTimeDilation()
	{
		TimeScaleComp?.RemoveForeverTimeScale(SelfBeHitTimeScaleId);
		SelfBeHitTimeScaleId = 0;
	}

	public void SetBeHitTimeDilation(float timeDilation, float duration = 200f)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		if (MathUtils.Instance.IsNearlyEqual((double)SelfCenterTimeDilationInternal, 1.0, (double?)null))
		{
			SetSelfBeHitTimeDilation(timeDilation);
			TimerHandle? timerHandle = TimerHandle;
			if (timerHandle != null && timerHandle.Valid())
			{
				TimerSystem.Instance.Remove(TimerHandle);
				TimerHandle = null;
			}
			TimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float delta) =>
			{
				RemoveSelfBeHitTimeDilation();
			}), duration, (Stat)null, (string)null, true, CharacterModel.Instance.InverseSelfCenteredTimeDilation);
		}
	}

	public void AddEffect(int handleId)
	{
		if (CheckValid() && ((EntityComponent)this).Active && EffectSystem.Instance.IsValid(handleId))
		{
			EffectHandleSet.Add(handleId);
			PawnTimeScaleComponent? pawnTimeScaleComp = PawnTimeScaleComp;
			if (pawnTimeScaleComp != null && ((EntityComponent)pawnTimeScaleComp).Valid)
			{
				EffectUtil.SetEffectTimeScale(handleId, PawnTimeScaleComp, ((EntityComponent)PawnTimeScaleComp).TimeDilation);
			}
		}
	}

	public void RemoveEffect(int effectHandle)
	{
		if (CheckValid())
		{
			ToRemoveEffectHandleSet.Add(effectHandle);
		}
	}

	private void ClearEffect()
	{
		if (!CheckValid() || EffectHandleSet.Count <= 0)
		{
			return;
		}
		foreach (int item in EffectHandleSet)
		{
			if (EffectSystem.Instance.IsValid(item))
			{
				EffectSystem.Instance.SetTimeScale(item, 1f, ignoreGlobalTimeScale: true);
			}
		}
		EffectHandleSet.Clear();
		ToRemoveEffectHandleSet.Clear();
	}

	protected override void OnChangeTimeDilation(float timeDilation)
	{
		if (!CheckValid() || EffectHandleSet.Count <= 0)
		{
			return;
		}
		foreach (int item in EffectHandleSet)
		{
			if (!EffectSystem.Instance.IsValid(item))
			{
				ToRemoveEffectHandleSet.Add(item);
				continue;
			}
			PawnTimeScaleComponent? pawnTimeScaleComp = PawnTimeScaleComp;
			if (pawnTimeScaleComp != null && ((EntityComponent)pawnTimeScaleComp).Valid)
			{
				EffectUtil.SetEffectTimeScale(item, PawnTimeScaleComp, ((EntityComponent)PawnTimeScaleComp).TimeDilation);
			}
			else
			{
				EffectSystem.Instance.SetTimeScale(item, 1f, ignoreGlobalTimeScale: true);
			}
		}
		foreach (int item2 in ToRemoveEffectHandleSet)
		{
			EffectHandleSet.Remove(item2);
		}
		ToRemoveEffectHandleSet.Clear();
	}

	private bool CheckValid()
	{
		return Inited;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterSelfCenterComponent characterSelfCenterComponent = (CharacterSelfCenterComponent)(object)componentTemplate;
		if (characterSelfCenterComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (characterSelfCenterComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterSelfCenterComponent.TimeScaleComp == null)
		{
			TimeScaleComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TimeScaleComp), "TimeScaleComp"))
		{
			return false;
		}
		if (characterSelfCenterComponent.FrozenComp == null)
		{
			FrozenComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FrozenComp), "FrozenComp"))
		{
			return false;
		}
		if (characterSelfCenterComponent.FollowComp == null)
		{
			FollowComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FollowComp), "FollowComp"))
		{
			return false;
		}
		if (characterSelfCenterComponent.PawnTimeScaleComp == null)
		{
			PawnTimeScaleComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PawnTimeScaleComp), "PawnTimeScaleComp"))
		{
			return false;
		}
		if (characterSelfCenterComponent.EffectHandleSet == null)
		{
			EffectHandleSet = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(EffectHandleSet), "EffectHandleSet"))
		{
			return false;
		}
		if (characterSelfCenterComponent.ToRemoveEffectHandleSet == null)
		{
			ToRemoveEffectHandleSet = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(ToRemoveEffectHandleSet), "ToRemoveEffectHandleSet"))
		{
			return false;
		}
		SelfCenterTimeDilationInternal = characterSelfCenterComponent.SelfCenterTimeDilationInternal;
		WithFollow = characterSelfCenterComponent.WithFollow;
		if (characterSelfCenterComponent.TimerHandle == null)
		{
			TimerHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TimerHandle), "TimerHandle"))
		{
			return false;
		}
		SelfCenteredTimeScaleId = characterSelfCenterComponent.SelfCenteredTimeScaleId;
		SelfBeHitTimeScaleId = characterSelfCenterComponent.SelfBeHitTimeScaleId;
		Inited = characterSelfCenterComponent.Inited;
		return true;
	}
}
