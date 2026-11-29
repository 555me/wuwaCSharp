using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class StrengthItem : StrengthItemBase
{
	public enum EChildType
	{
		LowItem,
		NormalItem,
		NoneItem,
		TemporaryItem,
		BuffItem,
		DeBuffItem,
		DisableItem,
		LowBarSprite,
		NormalBarSprite,
		TemporaryBarSprite,
		StrengthSingleLineItem,
		StrengthLineItem,
		TemporarySingleLineItem,
		TemporaryLineItem,
		AnimStart,
		AnimClose,
		AnimFull,
		AnimNone,
		AnimPickUp,
		AnimTempStart,
		AnimTempClose,
		AutoMovingItem
	}

	private enum EState
	{
		Full,
		Normal,
		Low,
		None
	}

	private enum EAutoMovingState
	{
		None,
		Moving,
		AutoMoving
	}

	private enum EStrengthBuffType
	{
		None,
		Buff,
		DeBuff
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public StrengthItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			StrengthItem strengthItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					strengthItem.AutoMovingItem = new AutoMovingItem();
					UniTask val = strengthItem.AutoMovingItem.CreateByActorAsync(((UActorComponent)strengthItem.GetItem(21)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__47>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const int PRELOAD_SINGLE_STRENGTH_ITEM_COUNT = 5;

	private const int PRELOAD_SINGLE_TEMPORARY_STRENGTH_ITEM_COUNT = 1;

	private const float TEMPORARY_STRENGTH_LERP_TIME = 300f;

	private const float CLOSE_ANIM_TIME = 250f;

	private const float FULL_ANIM_TIME = 300f;

	private const float TEMP_CLOSE_ANIM_TIME = 330f;

	protected bool IsNormalState = true;

	private EState StrengthState;

	private EStrengthBuffType BuffType;

	private readonly List<UUIItem> StrengthSingleLineActorList = new List<UUIItem>();

	private readonly List<UUIItem> TemporaryStrengthSingleLineActorList = new List<UUIItem>();

	private FRotator RotationCache = new FRotator(0f, 0f, 0f);

	private float Strength;

	private float TemporaryStrength;

	private float SingleStrengthValue;

	private int MaxSingleStrengthItemCount = 1;

	private float SingleTemporaryStrengthValue;

	private float LerpTime;

	private float CurrentTemporaryStrengthPercent;

	private float TargetTemporaryStrengthPercent;

	private bool IsTemporaryVisible;

	private bool IsStarted;

	private TimerHandle? CloseAnimTimer;

	private TimerHandle? FullAnimTimer;

	private TimerHandle? TempCloseAnimTimer;

	[StaticVariableRuleIgnore]
	private static readonly Stat CloseAnimTimerStat = Stat.Create("StrengthCloseAnim", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat FullAnimTimerStat = Stat.Create("StrengthFullAnim", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat TempCloseAnimTimerStat = Stat.Create("StrengthTempCloseAnim", "", "");

	private float StrengthCurrentValue;

	private float MaxStrengthBaseValue;

	private float MaxStrengthCurrentValue;

	private float LowEndurancePercent;

	private bool AutoMovingSettingEnable;

	private int AutoMovingProgressAnimTime = 1000;

	private AutoMovingItem? AutoMovingItem;

	private EAutoMovingState AutoMovingState;

	private bool HasAutoMovingTag;

	private bool StrengthVisible;

	private bool AutoMovingVisible;

	protected virtual int ResolveChildType(int name)
	{
		return name;
	}

	protected new UUIItem? GetItem(int name)
	{
		return base.GetItem(ResolveChildType(name));
	}

	protected new UUISprite? GetSprite(int name)
	{
		return base.GetSprite(ResolveChildType(name));
	}

	protected override void OnRegisterComponent()
	{
		int num = 22;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__47))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		RootItem.SetAnchorAlign((UIAnchorHorizontalAlign)2, (UIAnchorVerticalAlign)2);
		RootItem.SetPivot(new FVector2D(0.5f, 0.5f));
		RootItem.SetAnchorOffset(Vector2D.ZeroVector);
		for (int i = 0; i < 5; i++)
		{
			AddSingleStrengthItem(i == 0);
		}
		for (int j = 0; j < 1; j++)
		{
			AddTemporarySingleStrengthItem(j == 0);
		}
		LowEndurancePercent = (float)ConfigCommonParamById.GetIntConfig("LowEndurancePercent").GetValueOrDefault() / 10000f;
		SingleStrengthValue = ConfigCommonParamById.GetIntConfig("SingleStrengthValue").GetValueOrDefault();
		MaxSingleStrengthItemCount = ConfigCommonParamById.GetIntConfig("MaxSingleStrengthItemCount") ?? 1;
		SingleTemporaryStrengthValue = ConfigCommonParamById.GetIntConfig("SingleTemporaryStrengthValue").GetValueOrDefault();
		CurrentTemporaryStrengthPercent = 0f;
		TargetTemporaryStrengthPercent = 0f;
		StrengthVisible = false;
		InitUi();
		InitAllTweenAnim();
		RefreshStrengthPercent();
		RefreshTemporaryPercent();
		RefreshTemporaryVisible();
		RefreshSingleStrengthItemRotation();
		RefreshAutoMovingSetting(isStart: true);
		RefreshAutoMoving();
		RefreshVisible();
		base.OnStart();
	}

	protected virtual void InitUi()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetAlpha(0f);
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetAlpha(0f);
		}
	}

	protected override void OnBeforeDestroy()
	{
		IsTemporaryVisible = false;
		IsStarted = false;
		DestroyCloseAnimTimer();
		DestroyFullAnimTimer();
		DestroyTempCloseAnimTimer();
		base.OnBeforeDestroy();
	}

	protected override void OnAddEvents()
	{
		if (EventSystem.Instance.Has<bool>(EEventName.AutoMovingSettingChanged, AutoMovingSettingChanged))
		{
			OnRemoveEvents();
		}
		EventSystem.Instance.Add<bool>(EEventName.AutoMovingSettingChanged, AutoMovingSettingChanged);
		FormationAttributeController.Instance.AddValueListener(EFormationAttributeId.Strength, OnStrengthChanged);
		FormationAttributeController.Instance.AddMaxListener(EFormationAttributeId.Strength, OnStrengthMaxChanged);
	}

	protected override void OnRemoveEvents()
	{
		if (EventSystem.Instance.Has<bool>(EEventName.AutoMovingSettingChanged, AutoMovingSettingChanged))
		{
			EventSystem.Instance.Remove<bool>(EEventName.AutoMovingSettingChanged, AutoMovingSettingChanged);
		}
		FormationAttributeController.Instance.RemoveValueListener(EFormationAttributeId.Strength, OnStrengthChanged);
		FormationAttributeController.Instance.RemoveMaxListener(EFormationAttributeId.Strength, OnStrengthMaxChanged);
	}

	protected override void OnAddEntityEvents()
	{
		BaseTagComponent baseTagComponent = RoleData?.GameplayTagComponent;
		if (baseTagComponent != null)
		{
			ListenForTagAddOrRemove(baseTagComponent, GameplayTagDefine.EGameplayTagId["功能.人物属性.体力增益"], OnStrengthBuff);
			ListenForTagAddOrRemove(baseTagComponent, GameplayTagDefine.EGameplayTagId["功能.人物属性.体力减益"], OnStrengthDeBuff);
			ListenForTagAddOrRemove(baseTagComponent, GameplayTagDefine.EGameplayTagId["功能.人物属性.体力禁用"], OnStrengthDisable);
			ListenForTagAddOrRemove(baseTagComponent, GameplayTagDefine.EGameplayTagId["角色.Common.BUFFID.体力恢复"], OnStrengthRecover);
			ListenForTagAddOrRemove(baseTagComponent, GameplayTagDefine.EGameplayTagId["功能.功能制作.保持持续奔跑"], OnEnterAutoMoving);
		}
	}

	protected override void OnRefreshRoleData()
	{
		if (RoleData != null)
		{
			RefreshBuffState();
			RefreshEnableState();
			RefreshTemporaryVisible();
			HasAutoMovingTag = RoleData.GameplayTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.保持持续奔跑"]) ?? false;
		}
	}

	protected override void OnEnableByHighPriority(bool b)
	{
		RefreshVisible();
	}

	public override void Tick(float delta)
	{
		LerpTemporaryPercent(delta);
		RefreshAutoMoving();
	}

	private void AutoMovingSettingChanged(bool enable)
	{
		RefreshAutoMovingSetting();
		RefreshAutoMoving();
	}

	private void RefreshStrengthPercent()
	{
		StrengthCurrentValue = FormationAttributeController.Instance.GetValue(EFormationAttributeId.Strength);
		MaxStrengthBaseValue = FormationAttributeController.Instance.GetBaseMax(EFormationAttributeId.Strength);
		MaxStrengthCurrentValue = FormationAttributeController.Instance.GetMax(EFormationAttributeId.Strength);
		SetStrengthPercent(StrengthCurrentValue, MaxStrengthBaseValue);
	}

	private void RefreshSingleStrengthItemRotation()
	{
		float maxStrength = MaxStrengthCurrentValue - MaxStrengthBaseValue;
		RefreshSingleStrengthItemRotationInner(MaxStrengthBaseValue);
		RefreshSingleTemporaryStrengthItemRotation(maxStrength);
		RefreshSingleTemporaryStrengthItemVisible(maxStrength);
	}

	private void RefreshStrengthState()
	{
		if (CanRefreshTemporaryStrength())
		{
			if (GetTemporaryStrength() > 0f)
			{
				SetTemporaryVisible(bVisible: true);
				PlayTemporaryAnim(bVisible: true);
			}
			else
			{
				PlayTemporaryAnim(bVisible: false);
			}
		}
		else
		{
			SetTemporaryVisible(bVisible: false);
		}
		if (StrengthCurrentValue >= MaxStrengthCurrentValue)
		{
			if (StrengthState != EState.Full)
			{
				StrengthState = EState.Full;
				SetNone(bNone: false);
				StopNoneAnim();
				SetNormal(bNormal: true);
				PlayFullAnim();
			}
			return;
		}
		if (StrengthCurrentValue <= 0f)
		{
			if (StrengthState != EState.None)
			{
				StrengthState = EState.None;
				SetNone(bNone: true);
				PlayNoneAnim();
			}
			return;
		}
		bool flag = StrengthCurrentValue / MaxStrengthCurrentValue > LowEndurancePercent;
		EState eState = (flag ? EState.Normal : EState.Low);
		if (StrengthState != eState)
		{
			StrengthState = eState;
			SetNone(bNone: false);
			StopNoneAnim();
			SetNormal(flag);
			StrengthVisible = true;
			RefreshVisible();
			PlayStartAnim();
		}
	}

	private void OnStrengthChanged(EFormationAttributeId attributeId, float newValue, float oldValue)
	{
		RefreshStrengthPercent();
		RefreshTemporaryPercent();
		RefreshStrengthState();
	}

	private void OnStrengthMaxChanged(EFormationAttributeId attributeId, float newValue, float oldValue)
	{
		RefreshStrengthPercent();
		RefreshSingleStrengthItemRotation();
	}

	private void OnStrengthBuff(int tagId, bool tagExists)
	{
		SetBuff(tagExists ? EStrengthBuffType.Buff : EStrengthBuffType.None);
	}

	private void OnStrengthDeBuff(int tagId, bool tagExists)
	{
		SetBuff(tagExists ? EStrengthBuffType.DeBuff : EStrengthBuffType.None);
	}

	private void OnStrengthDisable(int tagId, bool tagExists)
	{
		SetEnable(!tagExists);
	}

	private void OnStrengthRecover(int tagId, bool tagExists)
	{
		PlayPickUpAnim();
	}

	private void OnEnterAutoMoving(int tagId, bool tagExists)
	{
		HasAutoMovingTag = tagExists;
	}

	protected virtual void SetNormal(bool bNormal)
	{
		if (IsNormalState != bNormal)
		{
			IsNormalState = bNormal;
			UUIItem item = GetItem(0);
			UUIItem item2 = GetItem(1);
			if (item.IsUIActiveSelf() == bNormal)
			{
				item.SetUIActive(!bNormal);
			}
			if (item.IsUIActiveSelf() != bNormal)
			{
				item2.SetUIActive(bNormal);
			}
		}
	}

	private void SetBuff(EStrengthBuffType buffType)
	{
		if (BuffType == buffType)
		{
			return;
		}
		BuffType = buffType;
		UUIItem item = GetItem(4);
		UUIItem item2 = GetItem(5);
		switch (buffType)
		{
		case EStrengthBuffType.None:
			if (item.IsUIActiveSelf())
			{
				item.SetUIActive(false);
			}
			if (item2.IsUIActiveSelf())
			{
				item2.SetUIActive(false);
			}
			break;
		case EStrengthBuffType.Buff:
			if (!item.IsUIActiveSelf())
			{
				item.SetUIActive(true);
			}
			if (item2.IsUIActiveSelf())
			{
				item2.SetUIActive(false);
			}
			break;
		case EStrengthBuffType.DeBuff:
			if (item.IsUIActiveSelf())
			{
				item.SetUIActive(false);
			}
			if (!item2.IsUIActiveSelf())
			{
				item2.SetUIActive(true);
			}
			break;
		}
	}

	protected void SetEnable(bool bEnable)
	{
		UUIItem item = GetItem(6);
		if (item.IsUIActiveSelf() == bEnable)
		{
			item.SetUIActive(!bEnable);
		}
	}

	protected void SetNone(bool bNone)
	{
		UUIItem item = GetItem(2);
		if (item.IsUIActiveSelf() != bNone)
		{
			item.SetUIActive(bNone);
		}
	}

	protected bool SetStrengthPercent(float strength, float maxStrength)
	{
		if (Strength == strength)
		{
			return false;
		}
		Strength = strength;
		float fillAmount = ((maxStrength <= 0f) ? 0f : (strength / maxStrength));
		GetSprite(8).SetFillAmount(fillAmount);
		GetSprite(7).SetFillAmount(fillAmount);
		RefreshSingleStrengthItemVisible(maxStrength);
		return true;
	}

	private void RefreshSingleStrengthItemRotationInner(float maxStrength)
	{
		int num = (int)Math.Floor(maxStrength / SingleStrengthValue);
		if (num > MaxSingleStrengthItemCount)
		{
			num = MaxSingleStrengthItemCount;
		}
		float num2 = 360f / (float)num;
		float num3 = 0f;
		for (int i = 0; i < num; i++)
		{
			UUIItem obj = ((i < StrengthSingleLineActorList.Count) ? StrengthSingleLineActorList[i] : AddSingleStrengthItem());
			RotationCache.Yaw = num3;
			obj.SetUIRelativeRotation(ref RotationCache);
			num3 += num2;
		}
	}

	private void RefreshSingleStrengthItemVisible(float maxStrength)
	{
		int num = (int)Math.Floor(maxStrength / SingleStrengthValue);
		if (num > MaxSingleStrengthItemCount)
		{
			num = MaxSingleStrengthItemCount;
		}
		for (int i = 0; i < StrengthSingleLineActorList.Count; i++)
		{
			bool flag = i < num;
			UUIItem val = StrengthSingleLineActorList[i];
			if (val.IsUIActiveSelf() != flag)
			{
				val.SetUIActive(flag);
			}
		}
	}

	private UUIItem AddSingleStrengthItem(bool isFirst = false)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(11);
		UUIItem item2 = GetItem(10);
		UUIItem val;
		if (isFirst)
		{
			val = item2;
		}
		else
		{
			UActorComponent componentByClass = LguiUtil.Instance.DuplicateActor(((UActorComponent)item2).GetOwner(), (USceneComponent?)(object)item).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
			val = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
		}
		StrengthSingleLineActorList.Add(val);
		return val;
	}

	private void RefreshBuffState()
	{
		BattleUiRoleData? roleData = RoleData;
		if (roleData != null && roleData.GameplayTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["功能.人物属性.体力增益"]) == true)
		{
			SetBuff(EStrengthBuffType.Buff);
			return;
		}
		BattleUiRoleData? roleData2 = RoleData;
		if (roleData2 != null && roleData2.GameplayTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["功能.人物属性.体力减益"]) == true)
		{
			SetBuff(EStrengthBuffType.DeBuff);
		}
		else
		{
			SetBuff(EStrengthBuffType.None);
		}
	}

	private void RefreshEnableState()
	{
		bool valueOrDefault = RoleData?.GameplayTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["功能.人物属性.体力禁用"]) == true;
		SetEnable(!valueOrDefault);
	}

	private void RefreshTemporaryPercent()
	{
		if (CanRefreshTemporaryStrength())
		{
			float strength = StrengthCurrentValue - MaxStrengthBaseValue;
			float maxStrength = MaxStrengthCurrentValue - MaxStrengthBaseValue;
			SetTemporaryStrengthPercent(strength, maxStrength);
		}
	}

	private void RefreshTemporaryVisible()
	{
		PlayTemporaryAnim(CanRefreshTemporaryStrength());
	}

	private bool CanRefreshTemporaryStrength()
	{
		if (GetTemporaryStrength() <= 0f)
		{
			return !(MaxStrengthCurrentValue <= MaxStrengthBaseValue);
		}
		return true;
	}

	private float GetTemporaryStrength()
	{
		return StrengthCurrentValue - MaxStrengthBaseValue;
	}

	private void SetTemporaryVisible(bool bVisible)
	{
		UUIItem item = GetItem(3);
		if (item.IsUIActiveSelf() != bVisible)
		{
			item.SetUIActive(bVisible);
		}
	}

	private void PlayTemporaryAnim(bool bVisible)
	{
		if (IsTemporaryVisible != bVisible)
		{
			IsTemporaryVisible = bVisible;
			if (bVisible)
			{
				StopTemporaryCloseAnim();
				PlayTemporaryStartAnim();
			}
			else
			{
				StopTemporaryStartAnim();
				PlayTemporaryCloseAnim();
			}
		}
	}

	private void SetTemporaryStrengthPercent(float strength, float maxStrength)
	{
		if (TemporaryStrength != strength)
		{
			TargetTemporaryStrengthPercent = ((maxStrength <= 0f) ? 0f : (strength / maxStrength));
			TemporaryStrength = strength;
			RefreshSingleTemporaryStrengthItemVisible(maxStrength);
		}
	}

	private void RefreshSingleTemporaryStrengthItemRotation(float maxStrength)
	{
		int num = (int)Math.Floor(maxStrength / SingleTemporaryStrengthValue);
		if (num > MaxSingleStrengthItemCount)
		{
			num = MaxSingleStrengthItemCount;
		}
		float num2 = 360f / (float)num;
		float num3 = 0f;
		for (int i = 0; i < num; i++)
		{
			UUIItem obj = ((i < TemporaryStrengthSingleLineActorList.Count) ? TemporaryStrengthSingleLineActorList[i] : AddTemporarySingleStrengthItem());
			RotationCache.Yaw = num3;
			obj.SetUIRelativeRotation(ref RotationCache);
			num3 += num2;
		}
	}

	private void RefreshSingleTemporaryStrengthItemVisible(float maxStrength)
	{
		int num = (int)Math.Floor(maxStrength / SingleTemporaryStrengthValue);
		if (num > MaxSingleStrengthItemCount)
		{
			num = MaxSingleStrengthItemCount;
		}
		for (int i = 0; i < TemporaryStrengthSingleLineActorList.Count; i++)
		{
			bool flag = i < num;
			UUIItem val = TemporaryStrengthSingleLineActorList[i];
			if (val.IsUIActiveSelf() != flag)
			{
				val.SetUIActive(flag);
			}
		}
	}

	private UUIItem AddTemporarySingleStrengthItem(bool isFirst = false)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(13);
		UUIItem item2 = GetItem(12);
		UUIItem val;
		if (isFirst)
		{
			val = item2;
		}
		else
		{
			UActorComponent componentByClass = LguiUtil.Instance.DuplicateActor(((UActorComponent)item2).GetOwner(), (USceneComponent?)(object)item).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
			val = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
		}
		TemporaryStrengthSingleLineActorList.Add(val);
		return val;
	}

	private void LerpTemporaryPercent(float delta)
	{
		if (GetActive() && CurrentTemporaryStrengthPercent != TargetTemporaryStrengthPercent)
		{
			LerpTime += delta;
			CurrentTemporaryStrengthPercent = MathUtils.Instance.Lerp(CurrentTemporaryStrengthPercent, TargetTemporaryStrengthPercent, LerpTime / 300f);
			GetSprite(9).SetFillAmount(CurrentTemporaryStrengthPercent);
			if (LerpTime >= 300f)
			{
				LerpTime = 0f;
			}
		}
	}

	private void InitAllTweenAnim()
	{
		InitTweenAnim(14);
		InitTweenAnim(15);
		InitTweenAnim(16);
		InitTweenAnim(17);
		InitTweenAnim(18);
		InitTweenAnim(19);
		InitTweenAnim(20);
	}

	private void PlayFullAnim()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		PlayTweenAnim(16);
		DestroyFullAnimTimer();
		FullAnimTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			FullAnimTimer = null;
			PlayCloseAnim();
			if (GetItem(3).IsUIActiveSelf())
			{
				PlayTemporaryCloseAnim();
			}
		}), 300f, FullAnimTimerStat, (string)null, true, 1f);
		IsTemporaryVisible = false;
		IsStarted = false;
	}

	private void StopFullAnim()
	{
		DestroyFullAnimTimer();
		StopTweenAnim(16);
	}

	private void DestroyFullAnimTimer()
	{
		if (FullAnimTimer != null)
		{
			TimerSystem.Instance.Remove(FullAnimTimer);
			FullAnimTimer = null;
		}
	}

	private void PlayStartAnim()
	{
		if (!IsStarted)
		{
			StopFullAnim();
			StopCloseAnim();
			PlayTweenAnim(14);
			IsStarted = true;
		}
	}

	private void PlayNoneAnim()
	{
		PlayTweenAnim(17);
	}

	private void StopNoneAnim()
	{
		StopTweenAnim(17);
	}

	private void PlayCloseAnim()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		PlayTweenAnim(15);
		DestroyCloseAnimTimer();
		CloseAnimTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			CloseAnimTimer = null;
			StrengthVisible = false;
			RefreshVisible();
		}), 250f, CloseAnimTimerStat, (string)null, true, 1f);
		IsStarted = false;
	}

	private void StopCloseAnim()
	{
		DestroyCloseAnimTimer();
		StopTweenAnim(15);
	}

	private void DestroyCloseAnimTimer()
	{
		if (CloseAnimTimer != null)
		{
			TimerSystem.Instance.Remove(CloseAnimTimer);
			CloseAnimTimer = null;
		}
	}

	private void PlayTemporaryStartAnim()
	{
		PlayTweenAnim(19);
	}

	private void StopTemporaryStartAnim()
	{
		StopTweenAnim(19);
	}

	private void PlayTemporaryCloseAnim()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		PlayTweenAnim(20);
		DestroyTempCloseAnimTimer();
		TempCloseAnimTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			TempCloseAnimTimer = null;
			SetTemporaryVisible(bVisible: false);
			IsTemporaryVisible = false;
		}), 330f, TempCloseAnimTimerStat, (string)null, true, 1f);
	}

	private void StopTemporaryCloseAnim()
	{
		DestroyTempCloseAnimTimer();
		StopTweenAnim(20);
	}

	private void DestroyTempCloseAnimTimer()
	{
		if (TempCloseAnimTimer != null)
		{
			TimerSystem.Instance.Remove(TempCloseAnimTimer);
			TempCloseAnimTimer = null;
		}
	}

	private void PlayPickUpAnim()
	{
		PlayTweenAnim(18);
	}

	private void RefreshVisible()
	{
		SetActive((StrengthVisible || AutoMovingVisible) && EnableByHighPriority);
	}

	private void RefreshAutoMovingSetting(bool isStart = false)
	{
		bool flag = BattleUiModel.Instance.FormationData?.AutoMovingSettingEnable ?? false;
		if (AutoMovingSettingEnable != flag)
		{
			if (flag)
			{
				AutoMovingProgressAnimTime = ConfigCommonParamById.GetIntConfig("ConstantSprintProgressAnimTime") ?? 1000;
			}
			else
			{
				AutoMovingItem?.SetVisible(bVisible: false);
			}
			AutoMovingSettingEnable = flag;
			AutoMovingVisible = flag;
			if (!isStart)
			{
				RefreshVisible();
			}
		}
	}

	private void RefreshAutoMoving()
	{
		if (!AutoMovingSettingEnable)
		{
			return;
		}
		BattleUiRoleData? roleData = RoleData;
		object obj;
		if (roleData == null)
		{
			obj = null;
		}
		else
		{
			EntityHandle? entityHandle = roleData.EntityHandle;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterInputComponent>() : null);
			}
		}
		CharacterInputComponent characterInputComponent = (CharacterInputComponent)obj;
		if (characterInputComponent == null)
		{
			return;
		}
		if (HasAutoMovingTag)
		{
			SetAutoMovingState(EAutoMovingState.AutoMoving, 1f);
			return;
		}
		InputContinuously autoMovingConfig = characterInputComponent.GetAutoMovingConfig();
		float num = Math.Max(0f, autoMovingConfig.GetDuration() - autoMovingConfig.GetCurrentTime());
		if (num > (float)AutoMovingProgressAnimTime)
		{
			SetAutoMovingState(EAutoMovingState.None);
			return;
		}
		float percent = 1f - num / (float)AutoMovingProgressAnimTime;
		SetAutoMovingState(EAutoMovingState.Moving, percent);
	}

	private void SetAutoMovingState(EAutoMovingState state, float percent = 0f)
	{
		if (AutoMovingItem == null)
		{
			return;
		}
		if (AutoMovingState == state)
		{
			if (AutoMovingState == EAutoMovingState.Moving)
			{
				AutoMovingItem.SetPercent(percent);
			}
		}
		else
		{
			AutoMovingState = state;
			AutoMovingItem.SetVisible(state != EAutoMovingState.None);
			AutoMovingItem.SetPercent(percent);
			AutoMovingItem.SetChangeColor(state == EAutoMovingState.AutoMoving);
		}
	}

	public StrengthItem()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
	}
}
