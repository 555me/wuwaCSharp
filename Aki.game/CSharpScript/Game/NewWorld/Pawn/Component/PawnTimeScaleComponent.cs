using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Pawn.Component;

public class PawnTimeScaleComponent : EntityComponent
{
	private class KeyedTimeScaleLock
	{
		public int Handle;

		public float Scale;

		public ETimeScaleSourceType SourceType;

		public bool NeedImmuneCheck;
	}

	private const float LIMIT_SCALE = 0f;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ESourceEffectGroup, List<ETimeScaleSourceType>> sourceEffectGroup;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ETimeScaleSourceGroup, List<ETimeScaleSourceType>> sourceTypeGroup;

	protected BaseActorComponent? ActorComp;

	private CharacterHitComponent? HitComp;

	protected float TimeScaleInternal = 1f;

	protected int? DisableHandle;

	protected float FreezeTimeScaleInternal = 1f;

	private float BulletHitDiscount = 1f;

	protected readonly PriorityQueue<TimeScale> TimeScaleList = new PriorityQueue<TimeScale>((Comparison<TimeScale>)CompareScalePriority);

	protected readonly Dictionary<int, TimeScale> TimeScaleMap = new Dictionary<int, TimeScale>();

	private int TimeScaleId = 1;

	protected readonly PriorityQueue<ForeverTimeScale> ForeverTimeScaleLogicView = new PriorityQueue<ForeverTimeScale>((Comparison<ForeverTimeScale>)CompareScalePriority);

	protected readonly PriorityQueue<ForeverTimeScale> ForeverTimeScaleViewOnly = new PriorityQueue<ForeverTimeScale>((Comparison<ForeverTimeScale>)CompareScalePriority);

	protected readonly Dictionary<int, ForeverTimeScale> ForeverTimeScaleMap = new Dictionary<int, ForeverTimeScale>();

	private readonly Dictionary<string, KeyedTimeScaleLock> KeyedTimeScaleLocks = new Dictionary<string, KeyedTimeScaleLock>();

	protected Dictionary<string, int> PauseLocks = new Dictionary<string, int>();

	protected Dictionary<string, int> NormalizeTimeScaleLocks = new Dictionary<string, int>();

	public float CurrentTimeScale => TimeScaleInternal;

	public float FreezeTimeScale => FreezeTimeScaleInternal;

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedTickInternal => true;

	public static ESourceEffectGroup getSourceEffectGroup(ETimeScaleSourceType sourceType)
	{
		foreach (var (result, list2) in sourceEffectGroup)
		{
			if (list2.Contains(sourceType))
			{
				return result;
			}
		}
		return ESourceEffectGroup.LogicAndView;
	}

	public static ETimeScaleSourceGroup getSourceGroup(ETimeScaleSourceType sourceType)
	{
		foreach (var (result, list2) in sourceTypeGroup)
		{
			if (list2.Contains(sourceType))
			{
				return result;
			}
		}
		return ETimeScaleSourceGroup.Default;
	}

	public static int CompareScalePriority(ForeverTimeScale scale1, ForeverTimeScale scale2)
	{
		if (scale1.SourceTypeGroup != scale2.SourceTypeGroup)
		{
			return scale2.SourceTypeGroup - scale1.SourceTypeGroup;
		}
		if (scale1.Priority != scale2.Priority)
		{
			return scale2.Priority - scale1.Priority;
		}
		if (scale1.TimeDilation != scale2.TimeDilation)
		{
			return scale1.TimeDilation.CompareTo(scale2.TimeDilation);
		}
		return scale2.EndTime.CompareTo(scale1.EndTime);
	}

	public static int CompareScalePriority(TimeScale scale1, TimeScale scale2)
	{
		if (scale1.SourceTypeGroup != scale2.SourceTypeGroup)
		{
			return scale2.SourceTypeGroup - scale1.SourceTypeGroup;
		}
		if (scale1.Priority != scale2.Priority)
		{
			return scale2.Priority - scale1.Priority;
		}
		if (scale1.TimeDilation != scale2.TimeDilation)
		{
			return scale1.TimeDilation.CompareTo(scale2.TimeDilation);
		}
		return scale2.EndTime.CompareTo(scale1.EndTime);
	}

	protected override bool OnInit()
	{
		TimeScaleList.Clear();
		TimeScaleMap.Clear();
		ForeverTimeScaleLogicView.Clear();
		ForeverTimeScaleViewOnly.Clear();
		ForeverTimeScaleMap.Clear();
		TimeScaleId = 1;
		KeyedTimeScaleLocks.Clear();
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		HitComp = ((EntityComponent)this).Entity.GetComponent<CharacterHitComponent>();
		SEntityProperty entityPropertyConfig = ActorComp.CreatureData.GetEntityPropertyConfig();
		BulletHitDiscount = (float)entityPropertyConfig.子弹受击顿帧时长比例 / 100f;
		return true;
	}

	protected virtual bool IsTimescaleValid(TimeScale timescale, float currentTime)
	{
		if (timescale.EndTime > timescale.GetCurrentTime())
		{
			return !timescale.MarkDelete;
		}
		return false;
	}

	protected override void OnTick(float delta)
	{
	}

	private int SetTimeScaleInternal(int priority, float timeDilation, UCurveFloat? curve, float duration, ETimeScaleSourceType sourceType, bool needAddSceneItemTag = false, bool immuneSelfCenter = false)
	{
		if (sourceType == ETimeScaleSourceType.OthersBullet)
		{
			duration *= BulletHitDiscount;
		}
		if (duration <= 0f)
		{
			return -1;
		}
		double num = (immuneSelfCenter ? Time.Instance.PlayerWorldTimeSeconds : Time.Instance.WorldTimeSeconds);
		double endTime = num + (double)duration;
		TimeScale timeScale = new TimeScale(num, endTime, priority, Math.Max(timeDilation, 0f), curve, duration, TimeScaleId++, sourceType, getSourceGroup(sourceType), needAddSceneItemTag, immuneSelfCenter);
		TimeScaleList.Push(timeScale);
		TimeScaleMap[timeScale.Id] = timeScale;
		return timeScale.Id;
	}

	public virtual int SetTimeScale(int priority, float timeDilation, UCurveFloat? curve, float duration, ETimeScaleSourceType sourceType, bool needAddSceneItemTag = false, bool immuneSelfCenter = false)
	{
		return SetTimeScaleInternal(priority, timeDilation, curve, duration, sourceType, needAddSceneItemTag, immuneSelfCenter);
	}

	private void RemoveTimeScaleInternal(int id)
	{
		if (TimeScaleMap.TryGetValue(id, out TimeScale value))
		{
			value.MarkDelete = true;
		}
	}

	public virtual void RemoveTimeScale(int id)
	{
		RemoveTimeScaleInternal(id);
	}

	public void RemoveAllTimeScale()
	{
		foreach (TimeScale value in TimeScaleMap.Values)
		{
			value.MarkDelete = true;
		}
	}

	public virtual int SetForeverTimeScale(ETimeScaleSourceType type, float timeScale, int priority = 0, bool refreshImmediately = false)
	{
		ForeverTimeScale foreverTimeScale = new ForeverTimeScale(priority, timeScale, type, getSourceGroup(type), TimeScaleId++);
		if (getSourceEffectGroup(type) == ESourceEffectGroup.ViewOnly)
		{
			ForeverTimeScaleViewOnly.Push(foreverTimeScale);
		}
		else
		{
			ForeverTimeScaleLogicView.Push(foreverTimeScale);
		}
		ForeverTimeScaleMap[foreverTimeScale.Id] = foreverTimeScale;
		if (refreshImmediately)
		{
			((EntityComponent)this).OnTick(0f);
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnForeverTimeDilationAdd, type, timeScale, priority);
		return foreverTimeScale.Id;
	}

	public virtual void RemoveForeverTimeScale(int id, bool refreshImmediately = false)
	{
		if (ForeverTimeScaleMap.TryGetValue(id, out ForeverTimeScale value))
		{
			value.MarkDelete = true;
			if (refreshImmediately)
			{
				((EntityComponent)this).OnTick(0f);
			}
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnForeverTimeDilationRemove, value.SourceType, value.TimeDilation, value.Priority);
		}
	}

	public float GetForeverTimeScale(int id)
	{
		ForeverTimeScale value;
		return (ForeverTimeScaleMap.TryGetValue(id, out value) ? value : null)?.TimeDilation ?? 1f;
	}

	public virtual void SetTimeScaleTicking(bool enable, string? reason = null)
	{
		if (enable && DisableHandle.HasValue)
		{
			if (((EntityComponent)this).Enable((int?)DisableHandle.Value, reason ?? "[PawnTimeScaleComponent] 开启Tick"))
			{
				DisableHandle = null;
			}
		}
		else if (!enable && !DisableHandle.HasValue)
		{
			DisableHandle = ((EntityComponent)this).Disable(reason ?? "[PawnTimeScaleComponent] 关闭Tick");
		}
	}

	private int SetLocalTimeScale(int priority, float timeDilation, UCurveFloat? curve, float duration, ETimeScaleSourceType sourceType, bool needAddSceneItemTag = false, bool immuneSelfCenter = false)
	{
		return SetTimeScaleInternal(priority, timeDilation, curve, duration, sourceType, needAddSceneItemTag, immuneSelfCenter);
	}

	private void ResetLocalTimeScale(int id)
	{
		RemoveTimeScaleInternal(id);
	}

	private void SetKeyedTimeScaleLock(string key, ETimeScaleSourceType sourceType, float scale, bool refreshImmediately = false, bool needImmuneCheck = false)
	{
		if (KeyedTimeScaleLocks.TryGetValue(key, out KeyedTimeScaleLock value) && value.Handle >= 0 && value.Scale == scale && value.SourceType == sourceType && value.NeedImmuneCheck == needImmuneCheck)
		{
			return;
		}
		ResetKeyedTimeScaleLock(key);
		int handle = -1;
		if (needImmuneCheck)
		{
			CharacterHitComponent? hitComp = HitComp;
			if (hitComp != null && hitComp.IsImmuneTimeScaleEffect())
			{
				goto IL_006e;
			}
		}
		handle = SetLocalTimeScale(int.MaxValue, scale, null, float.PositiveInfinity, sourceType);
		goto IL_006e;
		IL_006e:
		KeyedTimeScaleLocks[key] = new KeyedTimeScaleLock
		{
			Handle = handle,
			Scale = scale,
			SourceType = sourceType,
			NeedImmuneCheck = needImmuneCheck
		};
		if (refreshImmediately)
		{
			((EntityComponent)this).OnTick(0f);
		}
	}

	private void ResetKeyedTimeScaleLock(string key, bool refreshImmediately = false)
	{
		if (KeyedTimeScaleLocks.TryGetValue(key, out KeyedTimeScaleLock value))
		{
			if (value.Handle >= 0)
			{
				ResetLocalTimeScale(value.Handle);
			}
			KeyedTimeScaleLocks.Remove(key);
			if (refreshImmediately)
			{
				((EntityComponent)this).OnTick(0f);
			}
		}
	}

	public void AddPauseLock(string key)
	{
		SetKeyedTimeScaleLock(key, ETimeScaleSourceType.InnerPauseLock, 0f, refreshImmediately: false, needImmuneCheck: true);
		PauseLocks[key] = (KeyedTimeScaleLocks.TryGetValue(key, out KeyedTimeScaleLock value) ? value.Handle : (-1));
	}

	public void RemovePauseLock(string key)
	{
		ResetKeyedTimeScaleLock(key);
		PauseLocks.Remove(key);
	}

	public void ImmunePauseLock()
	{
		string[] array = new string[PauseLocks.Count];
		PauseLocks.Keys.CopyTo(array, 0);
		string[] array2 = array;
		foreach (string key in array2)
		{
			if (KeyedTimeScaleLocks.TryGetValue(key, out KeyedTimeScaleLock value) && value.Handle >= 0)
			{
				ResetLocalTimeScale(value.Handle);
				value.Handle = -1;
				KeyedTimeScaleLocks[key] = value;
				PauseLocks[key] = -1;
			}
		}
	}

	public void ResumePauseLock()
	{
		string[] array = new string[PauseLocks.Count];
		PauseLocks.Keys.CopyTo(array, 0);
		string[] array2 = array;
		foreach (string key in array2)
		{
			SetKeyedTimeScaleLock(key, ETimeScaleSourceType.InnerPauseLock, 0f, refreshImmediately: false, needImmuneCheck: true);
			PauseLocks[key] = (KeyedTimeScaleLocks.TryGetValue(key, out KeyedTimeScaleLock value) ? value.Handle : (-1));
		}
	}

	public bool HasPauseLock()
	{
		return PauseLocks.Count > 0;
	}

	public void AddNormalizeTimeScaleLock(string key, bool refreshImmediately = false)
	{
		SetKeyedTimeScaleLock(key, ETimeScaleSourceType.InnerNormalizeTimeScaleLock, 1f, refreshImmediately);
		NormalizeTimeScaleLocks[key] = (KeyedTimeScaleLocks.TryGetValue(key, out KeyedTimeScaleLock value) ? value.Handle : (-1));
	}

	public void RemoveNormalizeTimeScaleLock(string key, bool refreshImmediately = false)
	{
		ResetKeyedTimeScaleLock(key, refreshImmediately);
		NormalizeTimeScaleLocks.Remove(key);
	}

	public void AddForceTimeScale(float scale, string key, bool refreshImmediately = false, ETimeScaleSourceType sourceType = ETimeScaleSourceType.InnerForceTimeScale)
	{
		SetKeyedTimeScaleLock(key, sourceType, scale, refreshImmediately);
	}

	public void RemoveForceTimeScale(string key, bool refreshImmediately = false)
	{
		ResetKeyedTimeScaleLock(key, refreshImmediately);
	}

	public void AddDelayLock(string key)
	{
		AddNormalizeTimeScaleLock(key);
	}

	public void RemoveDelayLock(string key)
	{
		RemoveNormalizeTimeScaleLock(key);
	}

	public float GetTopForeverTimeScale(ESourceEffectGroup? effectGroup = null)
	{
		return GetTopForeverTimeScaleConfig(effectGroup)?.TimeDilation ?? 1f;
	}

	public ForeverTimeScale? GetTopForeverTimeScaleByList(PriorityQueue<ForeverTimeScale> list)
	{
		while (!list.Empty)
		{
			ForeverTimeScale top = list.Top;
			if (top == null)
			{
				return null;
			}
			if (!top.MarkDelete)
			{
				return top;
			}
			ForeverTimeScaleMap.Remove(top.Id);
			list.Pop();
		}
		return null;
	}

	public ForeverTimeScale? GetTopForeverTimeScaleConfig(ESourceEffectGroup? effectGroup = null)
	{
		if (!effectGroup.HasValue)
		{
			ForeverTimeScale topForeverTimeScaleByList = GetTopForeverTimeScaleByList(ForeverTimeScaleViewOnly);
			ForeverTimeScale topForeverTimeScaleByList2 = GetTopForeverTimeScaleByList(ForeverTimeScaleLogicView);
			if (topForeverTimeScaleByList == null)
			{
				return topForeverTimeScaleByList2;
			}
			if (topForeverTimeScaleByList2 == null)
			{
				return topForeverTimeScaleByList;
			}
			if (CompareScalePriority(topForeverTimeScaleByList, topForeverTimeScaleByList2) >= 0)
			{
				return topForeverTimeScaleByList2;
			}
			return topForeverTimeScaleByList;
		}
		if (effectGroup == ESourceEffectGroup.ViewOnly)
		{
			return GetTopForeverTimeScaleByList(ForeverTimeScaleViewOnly);
		}
		return GetTopForeverTimeScaleByList(ForeverTimeScaleLogicView);
	}

	public string GetDebugString()
	{
		string text = "";
		if (ForeverTimeScaleLogicView.Empty && ForeverTimeScaleViewOnly.Empty)
		{
			text += "没有生效的ForeverTimeScale\n";
		}
		else
		{
			ForeverTimeScale topForeverTimeScaleConfig = GetTopForeverTimeScaleConfig(ESourceEffectGroup.LogicAndView);
			if (topForeverTimeScaleConfig != null)
			{
				text += $"\t生效的LogicAndViewTimeScale: SourceType: {topForeverTimeScaleConfig.SourceType}, TimeDilation: {topForeverTimeScaleConfig.TimeDilation}\n";
			}
			ForeverTimeScale topForeverTimeScaleConfig2 = GetTopForeverTimeScaleConfig(ESourceEffectGroup.ViewOnly);
			if (topForeverTimeScaleConfig2 != null)
			{
				text += $"\t生效的ViewOnlyTimeScale: SourceType: {topForeverTimeScaleConfig2.SourceType}, TimeDilation: {topForeverTimeScaleConfig2.TimeDilation}\n";
			}
		}
		return text;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		PawnTimeScaleComponent pawnTimeScaleComponent = (PawnTimeScaleComponent)(object)componentTemplate;
		if (pawnTimeScaleComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (pawnTimeScaleComponent.HitComp == null)
		{
			HitComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HitComp), "HitComp"))
		{
			return false;
		}
		TimeScaleInternal = pawnTimeScaleComponent.TimeScaleInternal;
		DisableHandle = pawnTimeScaleComponent.DisableHandle;
		FreezeTimeScaleInternal = pawnTimeScaleComponent.FreezeTimeScaleInternal;
		BulletHitDiscount = pawnTimeScaleComponent.BulletHitDiscount;
		if (pawnTimeScaleComponent.TimeScaleList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TimeScaleList), "TimeScaleList"))
		{
			return false;
		}
		if (pawnTimeScaleComponent.TimeScaleMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TimeScaleMap), "TimeScaleMap"))
		{
			return false;
		}
		TimeScaleId = pawnTimeScaleComponent.TimeScaleId;
		if (pawnTimeScaleComponent.ForeverTimeScaleLogicView != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ForeverTimeScaleLogicView), "ForeverTimeScaleLogicView"))
		{
			return false;
		}
		if (pawnTimeScaleComponent.ForeverTimeScaleViewOnly != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ForeverTimeScaleViewOnly), "ForeverTimeScaleViewOnly"))
		{
			return false;
		}
		if (pawnTimeScaleComponent.ForeverTimeScaleMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ForeverTimeScaleMap), "ForeverTimeScaleMap"))
		{
			return false;
		}
		if (pawnTimeScaleComponent.KeyedTimeScaleLocks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)KeyedTimeScaleLocks), "KeyedTimeScaleLocks"))
		{
			return false;
		}
		if (pawnTimeScaleComponent.PauseLocks == null)
		{
			PauseLocks = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PauseLocks), "PauseLocks"))
		{
			return false;
		}
		if (pawnTimeScaleComponent.NormalizeTimeScaleLocks == null)
		{
			NormalizeTimeScaleLocks = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)NormalizeTimeScaleLocks), "NormalizeTimeScaleLocks"))
		{
			return false;
		}
		return true;
	}

	static PawnTimeScaleComponent()
	{
		Dictionary<ESourceEffectGroup, List<ETimeScaleSourceType>> dictionary = new Dictionary<ESourceEffectGroup, List<ETimeScaleSourceType>>();
		int num = 17;
		List<ETimeScaleSourceType> list = new List<ETimeScaleSourceType>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<ETimeScaleSourceType> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = ETimeScaleSourceType.DefaultTimeScale;
		num2++;
		span[num2] = ETimeScaleSourceType.MyBullet;
		num2++;
		span[num2] = ETimeScaleSourceType.OthersBullet;
		num2++;
		span[num2] = ETimeScaleSourceType.Counter;
		num2++;
		span[num2] = ETimeScaleSourceType.BeCountered;
		num2++;
		span[num2] = ETimeScaleSourceType.BattleSettlement;
		num2++;
		span[num2] = ETimeScaleSourceType.Buff;
		num2++;
		span[num2] = ETimeScaleSourceType.PanelQte;
		num2++;
		span[num2] = ETimeScaleSourceType.TimeStopMachine;
		num2++;
		span[num2] = ETimeScaleSourceType.InnerPauseLock;
		num2++;
		span[num2] = ETimeScaleSourceType.InnerNormalizeTimeScaleLock;
		num2++;
		span[num2] = ETimeScaleSourceType.InnerForceTimeScale;
		num2++;
		span[num2] = ETimeScaleSourceType.Portal;
		num2++;
		span[num2] = ETimeScaleSourceType.DeathEffect;
		num2++;
		span[num2] = ETimeScaleSourceType.SelfCentered;
		num2++;
		span[num2] = ETimeScaleSourceType.ElementalField;
		num2++;
		span[num2] = ETimeScaleSourceType.WithKscEntityUpdate;
		dictionary[ESourceEffectGroup.LogicAndView] = list;
		num2 = 1;
		List<ETimeScaleSourceType> list2 = new List<ETimeScaleSourceType>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		span = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span[num] = ETimeScaleSourceType.SelfBeHit;
		dictionary[ESourceEffectGroup.ViewOnly] = list2;
		sourceEffectGroup = dictionary;
		Dictionary<ETimeScaleSourceGroup, List<ETimeScaleSourceType>> dictionary2 = new Dictionary<ETimeScaleSourceGroup, List<ETimeScaleSourceType>>();
		num = 12;
		List<ETimeScaleSourceType> list3 = new List<ETimeScaleSourceType>(num);
		CollectionsMarshal.SetCount(list3, num);
		span = CollectionsMarshal.AsSpan(list3);
		num2 = 0;
		span[num2] = ETimeScaleSourceType.DefaultTimeScale;
		num2++;
		span[num2] = ETimeScaleSourceType.MyBullet;
		num2++;
		span[num2] = ETimeScaleSourceType.OthersBullet;
		num2++;
		span[num2] = ETimeScaleSourceType.Counter;
		num2++;
		span[num2] = ETimeScaleSourceType.BeCountered;
		num2++;
		span[num2] = ETimeScaleSourceType.Buff;
		num2++;
		span[num2] = ETimeScaleSourceType.PanelQte;
		num2++;
		span[num2] = ETimeScaleSourceType.TimeStopMachine;
		num2++;
		span[num2] = ETimeScaleSourceType.Portal;
		num2++;
		span[num2] = ETimeScaleSourceType.DeathEffect;
		num2++;
		span[num2] = ETimeScaleSourceType.ElementalField;
		num2++;
		span[num2] = ETimeScaleSourceType.WithKscEntityUpdate;
		dictionary2[ETimeScaleSourceGroup.Battle] = list3;
		num2 = 1;
		List<ETimeScaleSourceType> list4 = new List<ETimeScaleSourceType>(num2);
		CollectionsMarshal.SetCount(list4, num2);
		span = CollectionsMarshal.AsSpan(list4);
		num = 0;
		span[num] = ETimeScaleSourceType.SelfCentered;
		dictionary2[ETimeScaleSourceGroup.SelfCentered] = list4;
		num = 2;
		List<ETimeScaleSourceType> list5 = new List<ETimeScaleSourceType>(num);
		CollectionsMarshal.SetCount(list5, num);
		span = CollectionsMarshal.AsSpan(list5);
		num2 = 0;
		span[num2] = ETimeScaleSourceType.SelfBeHit;
		num2++;
		span[num2] = ETimeScaleSourceType.InnerForceTimeScale;
		dictionary2[ETimeScaleSourceGroup.AdvancedBattle] = list5;
		num2 = 2;
		List<ETimeScaleSourceType> list6 = new List<ETimeScaleSourceType>(num2);
		CollectionsMarshal.SetCount(list6, num2);
		span = CollectionsMarshal.AsSpan(list6);
		num = 0;
		span[num] = ETimeScaleSourceType.InnerPauseLock;
		num++;
		span[num] = ETimeScaleSourceType.InnerNormalizeTimeScaleLock;
		dictionary2[ETimeScaleSourceGroup.ULT] = list6;
		num = 1;
		List<ETimeScaleSourceType> list7 = new List<ETimeScaleSourceType>(num);
		CollectionsMarshal.SetCount(list7, num);
		span = CollectionsMarshal.AsSpan(list7);
		num2 = 0;
		span[num2] = ETimeScaleSourceType.BattleSettlement;
		dictionary2[ETimeScaleSourceGroup.BattleFinish] = list7;
		sourceTypeGroup = dictionary2;
	}
}
