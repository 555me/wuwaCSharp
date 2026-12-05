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

public class MotorcycleStrengthItem : StrengthItemBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleStrengthItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Expected Obj, but got Unknown
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Expected Obj, but got Unknown
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleStrengthItem CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d8;
				}
				if (CS_0024_003C_003E8__locals9.CloseAnimPromise == null)
				{
					CS_0024_003C_003E8__locals9.DestroyCloseAnimTimer();
					CS_0024_003C_003E8__locals9.CloseAnimPromise = new CustomPromise();
					CS_0024_003C_003E8__locals9.CloseAnimTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						CS_0024_003C_003E8__locals9.CloseAnimTimer = null;
						if (CS_0024_003C_003E8__locals9.CloseAnimPromise != null)
						{
							CS_0024_003C_003E8__locals9.CloseAnimPromise.SetResult();
							CS_0024_003C_003E8__locals9.CloseAnimPromise = null;
						}
					}), 250f, CloseAnimTimerStat, (string)null, true, 1f);
					UniTask promise = CS_0024_003C_003E8__locals9.CloseAnimPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_00d8;
				}
				Log.Instance.Warn((ELogModule)170, (ELogAuthor)17, "重复隐藏摩托车体力条", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00d8:
				val.GetResult();
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleStrengthItem _003C_003E4__this;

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
			MotorcycleStrengthItem motorcycleStrengthItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorcycleStrengthItem.AutoMovingItem = new MotorcycleAutoMovingItem();
					UniTask val = motorcycleStrengthItem.AutoMovingItem.CreateByActorAsync(((UActorComponent)motorcycleStrengthItem.GetItem(10)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val2, ref this);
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

	private const int CLOSE_ANIM_TIME = 250;

	private const int PRELOAD_SINGLE_STRENGTH_ITEM_COUNT = 3;

	private static readonly int autoAcceleratorTagId = GameplayTagDefine.EGameplayTagId["载具.摩托.移动.油门维持"];

	private static readonly int autoNitrogenTagId = GameplayTagDefine.EGameplayTagId["载具.摩托.移动.氮气维持"];

	private bool IsNormalState = true;

	private bool IsFullState = true;

	private bool IsDriving;

	private bool IsLock;

	private bool IsHideTag;

	private float LowEndurancePercent;

	private float SingleStrengthValue;

	private int MaxSingleStrengthItemCount = 1;

	private readonly List<UUIItem> StrengthSingleLineActorList = new List<UUIItem>();

	private float StrengthCurrentValue;

	private float MaxStrengthCurrentValue;

	private FRotator RotationCache = new FRotator(0f, 0f, 0f);

	private bool CurBarVisible;

	private TimerHandle? CloseAnimTimer;

	private CustomPromise? CloseAnimPromise;

	[StaticVariableRuleIgnore]
	private static readonly Stat CloseAnimTimerStat = Stat.Create("MotorcycleStrengthCloseAnim", "", "");

	private bool AutoAcceleratorSettingEnable;

	private bool AutoNitrogenSettingEnable;

	private MotorcycleAutoMovingItem? AutoMovingItem;

	private EMotorcycleAutoMovingState AutoMovingState;

	private EntityHandle? MotorcycleEntityHandle;

	private BaseTagComponent? MotorcycleTagComponent;

	private bool HasAutoAcceleratorTag;

	private bool HasAutoNitrogenTag;

	protected readonly List<ITagTask> MotorcycleTagTaskList = new List<ITagTask>();

	protected override string GetResourceId()
	{
		return "UiItem_EnergyRide";
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__22))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		for (int i = 0; i < 3; i++)
		{
			AddSingleStrengthItem(i == 0);
		}
		LowEndurancePercent = (float)ConfigCommonParamById.GetIntConfig("LowEndurancePercent").GetValueOrDefault() / 10000f;
		SingleStrengthValue = ConfigCommonParamById.GetIntConfig("MotorcycleSingleStrengthValue").GetValueOrDefault();
		MaxSingleStrengthItemCount = ConfigCommonParamById.GetIntConfig("MotorcycleMaxSingleStrengthItemCount") ?? 1;
		InitTweenAnim(7);
		InitTweenAnim(8);
		base.OnStart();
		CurBarVisible = false;
		GetItem(9).SetAlpha(0f);
		RefreshAutoMovingSetting(isStart: true);
		RefreshAutoMovingTag();
		RefreshAutoMoving(isStart: true);
		RefreshStrengthPercent(bForce: true);
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__24))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		DestroyCloseAnimTimer();
		DestroyAutoMoving();
		base.OnBeforeDestroy();
	}

	protected override void OnAddEvents()
	{
		FormationAttributeController.Instance.AddValueListener(EFormationAttributeId.MotorcycleStrength, OnStrengthChanged);
		FormationAttributeController.Instance.AddMaxListener(EFormationAttributeId.MotorcycleStrength, OnStrengthMaxChanged);
		EventSystem.Instance.Add<bool>(EEventName.MotorcycleAutoAcceleratorSettingChanged, AutoMovingSettingChanged);
		EventSystem.Instance.Add<bool>(EEventName.MotorcycleAutoNitrogenSettingChanged, AutoMovingSettingChanged);
		EventSystem.Instance.Add<bool>(EEventName.BattleUiMotorcycleStateChanged, OnMotorcycleStateChanged);
	}

	protected override void OnRemoveEvents()
	{
		FormationAttributeController.Instance.RemoveValueListener(EFormationAttributeId.MotorcycleStrength, OnStrengthChanged);
		FormationAttributeController.Instance.RemoveMaxListener(EFormationAttributeId.MotorcycleStrength, OnStrengthMaxChanged);
		EventSystem.Instance.Remove<bool>(EEventName.MotorcycleAutoAcceleratorSettingChanged, AutoMovingSettingChanged);
		EventSystem.Instance.Remove<bool>(EEventName.MotorcycleAutoNitrogenSettingChanged, AutoMovingSettingChanged);
		EventSystem.Instance.Remove<bool>(EEventName.BattleUiMotorcycleStateChanged, OnMotorcycleStateChanged);
	}

	protected override void OnAddEntityEvents()
	{
		if (RoleData != null)
		{
			BaseTagComponent gameplayTagComponent = RoleData.GameplayTagComponent;
			if (gameplayTagComponent != null)
			{
				ListenForTagAddOrRemove(gameplayTagComponent, GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.驾驶期间"], OnMotorcycleTagChanged);
				ListenForTagAddOrRemove(gameplayTagComponent, GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.氮气.无限氮气"], OnLockTagChanged);
				ListenForTagAddOrRemove(gameplayTagComponent, GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.功能开关.隐藏氮气条"], OnHideTagChanged);
			}
		}
	}

	protected override void OnRefreshRoleData()
	{
		if (RoleData != null)
		{
			IsDriving = RoleData.GameplayTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.驾驶期间"]) ?? false;
			IsLock = RoleData.GameplayTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.氮气.无限氮气"]) ?? false;
			IsHideTag = RoleData.GameplayTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.功能开关.隐藏氮气条"]) ?? false;
			RefreshLockState();
			RefreshVisible();
		}
	}

	private void OnStrengthChanged(EFormationAttributeId attributeId, float newValue, float oldValue)
	{
		RefreshStrengthPercent();
	}

	private void OnStrengthMaxChanged(EFormationAttributeId attributeId, float newValue, float oldValue)
	{
		RefreshStrengthPercent();
	}

	private void OnMotorcycleTagChanged(int tagId, bool tagExists)
	{
		if (IsDriving != tagExists)
		{
			IsDriving = tagExists;
			RefreshVisible();
		}
	}

	private void OnLockTagChanged(int tagId, bool tagExists)
	{
		if (IsLock != tagExists)
		{
			IsLock = tagExists;
			RefreshLockState();
			RefreshVisible();
		}
	}

	private void OnHideTagChanged(int tagId, bool tagExists)
	{
		if (IsHideTag != tagExists)
		{
			IsHideTag = tagExists;
			RefreshVisible();
		}
	}

	private UUIItem AddSingleStrengthItem(bool isFirst = false)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(3);
		UUIItem item2 = GetItem(4);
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

	private void RefreshStrengthPercent(bool bForce = false)
	{
		float value = FormationAttributeController.Instance.GetValue(EFormationAttributeId.MotorcycleStrength);
		float max = FormationAttributeController.Instance.GetMax(EFormationAttributeId.MotorcycleStrength);
		bool flag = value != StrengthCurrentValue;
		if (flag)
		{
			StrengthCurrentValue = value;
		}
		if (max != MaxStrengthCurrentValue)
		{
			flag = true;
			MaxStrengthCurrentValue = max;
			RefreshSingleStrengthItemVisible(max);
		}
		if (flag)
		{
			GetSprite(1).SetFillAmount(value / max);
		}
		RefreshStrengthState(bForce);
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
			UUIItem val = StrengthSingleLineActorList[i];
			bool flag = i < num;
			if (val.IsUIActiveSelf() != flag)
			{
				val.SetUIActive(flag);
			}
		}
		RefreshSingleStrengthItemRotation();
	}

	private void RefreshSingleStrengthItemRotation()
	{
		int num = (int)Math.Floor(MaxStrengthCurrentValue / SingleStrengthValue);
		if (num > MaxSingleStrengthItemCount)
		{
			num = MaxSingleStrengthItemCount;
		}
		float num2 = 360f / (float)num;
		float num3 = 0f;
		for (int i = 0; i < num; i++)
		{
			UUIItem val = ((StrengthSingleLineActorList.Count > i) ? StrengthSingleLineActorList[i] : null);
			if (val == null)
			{
				val = AddSingleStrengthItem();
			}
			RotationCache.Yaw = num3;
			val.SetUIRelativeRotation(ref RotationCache);
			num3 += num2;
		}
	}

	private void RefreshStrengthState(bool bForce = false)
	{
		float strengthCurrentValue = StrengthCurrentValue;
		float maxStrengthCurrentValue = MaxStrengthCurrentValue;
		bool bNormal = strengthCurrentValue / maxStrengthCurrentValue > LowEndurancePercent;
		SetNormal(bNormal, bForce);
		bool flag = strengthCurrentValue >= maxStrengthCurrentValue;
		if ((IsFullState != flag) | bForce)
		{
			IsFullState = flag;
			RefreshVisible();
		}
	}

	private void SetNormal(bool bNormal, bool bForce = false)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (IsNormalState != bNormal || bForce)
		{
			IsNormalState = bNormal;
			UUISprite sprite = GetSprite(1);
			bool flag = !bNormal;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag, ref val);
			UUISprite sprite2 = GetSprite(2);
			bool flag2 = !bNormal;
			val = ((UUIItem)sprite2).changeColor;
			((UUIItem)sprite2).SetChangeColor(flag2, ref val);
		}
	}

	protected override void OnEnableByHighPriority(bool b)
	{
		RefreshVisible();
	}

	private void RefreshVisible()
	{
		bool flag = !IsHideTag && (IsLock || (IsDriving && !IsFullState)) && EnableByHighPriority;
		bool flag2 = !IsHideTag && AutoMovingItem.GetTargetVisible();
		bool flag3 = flag | flag2;
		if (TargetActive != flag3)
		{
			SetActive(flag3);
		}
		if (CurBarVisible && !flag)
		{
			CurBarVisible = false;
			StopTweenAnim(7);
			PlayTweenAnim(8);
		}
		else if (!CurBarVisible & flag)
		{
			CurBarVisible = true;
			StopTweenAnim(8);
			PlayTweenAnim(7);
		}
	}

	private void RefreshLockState()
	{
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(IsLock);
		}
	}

	private void DestroyCloseAnimTimer()
	{
		if (CloseAnimTimer != null)
		{
			TimerSystem.Instance.Remove(CloseAnimTimer);
			CloseAnimTimer = null;
		}
		if (CloseAnimPromise != null)
		{
			CloseAnimPromise.SetResult();
			CloseAnimPromise = null;
		}
	}

	public override void Tick(float delta)
	{
		RefreshAutoMoving();
	}

	private void AutoMovingSettingChanged(bool enable)
	{
		RefreshAutoMovingSetting();
		RefreshAutoMovingTag();
		RefreshAutoMoving();
	}

	private void OnMotorcycleStateChanged(bool bEnable)
	{
		RefreshAutoMovingTag();
		RefreshAutoMoving();
	}

	private void RefreshAutoMovingSetting(bool isStart = false)
	{
		BattleUiMotorcycleData motorcycleData = BattleUiModel.Instance.MotorcycleData;
		if (AutoAcceleratorSettingEnable != motorcycleData.AutoAcceleratorSettingEnable || AutoNitrogenSettingEnable != motorcycleData.AutoNitrogenSettingEnable)
		{
			AutoAcceleratorSettingEnable = motorcycleData.AutoAcceleratorSettingEnable;
			AutoNitrogenSettingEnable = motorcycleData.AutoNitrogenSettingEnable;
			if (!AutoAcceleratorSettingEnable && !AutoNitrogenSettingEnable)
			{
				SetAutoMovingState(EMotorcycleAutoMovingState.None, 0f, isStart);
			}
		}
	}

	private void RefreshAutoMovingTag()
	{
		MotorcycleEntityHandle = null;
		ClearMotorcycleTagTask();
		if (!AutoAcceleratorSettingEnable && !AutoNitrogenSettingEnable)
		{
			return;
		}
		BattleUiMotorcycleData motorcycleData = BattleUiModel.Instance.MotorcycleData;
		if (motorcycleData.IsDriving)
		{
			MotorcycleEntityHandle = motorcycleData.MotorcycleEntityHandle;
			EntityHandle? motorcycleEntityHandle = MotorcycleEntityHandle;
			if (motorcycleEntityHandle == null || !motorcycleEntityHandle.Valid)
			{
				MotorcycleTagComponent = null;
				return;
			}
			MotorcycleTagComponent = ((Entity)MotorcycleEntityHandle.Entity).GetComponent<BaseTagComponent>();
			HasAutoAcceleratorTag = MotorcycleTagComponent.HasTag(autoAcceleratorTagId);
			HasAutoNitrogenTag = MotorcycleTagComponent.HasTag(autoNitrogenTagId);
			ListenForMotorcycleTagAddOrRemove(MotorcycleTagComponent, autoAcceleratorTagId, OnAutoAcceleratorTagChange);
			ListenForMotorcycleTagAddOrRemove(MotorcycleTagComponent, autoNitrogenTagId, OnAutoNitrogenTagChange);
		}
	}

	protected void ListenForMotorcycleTagAddOrRemove(BaseTagComponent tagComponent, int? tagId, Action<int, bool> callback)
	{
		ITagTask tagTask = tagComponent.ListenForTagAddOrRemove(tagId, callback.Invoke);
		if (tagTask != null)
		{
			MotorcycleTagTaskList.Add(tagTask);
		}
	}

	protected void ClearMotorcycleTagTask()
	{
		foreach (ITagTask motorcycleTagTask in MotorcycleTagTaskList)
		{
			motorcycleTagTask.EndTask();
		}
		MotorcycleTagTaskList.Clear();
	}

	private void OnAutoAcceleratorTagChange(int tagId, bool tagExists)
	{
		HasAutoAcceleratorTag = tagExists;
		RefreshAutoMoving();
	}

	private void OnAutoNitrogenTagChange(int tagId, bool tagExists)
	{
		HasAutoNitrogenTag = tagExists;
		RefreshAutoMoving();
	}

	private void RefreshAutoMoving(bool isStart = false)
	{
		if (!AutoAcceleratorSettingEnable && !AutoNitrogenSettingEnable)
		{
			return;
		}
		EntityHandle? motorcycleEntityHandle = MotorcycleEntityHandle;
		object obj;
		if (motorcycleEntityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = motorcycleEntityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<MotorcycleInputComponent>() : null);
		}
		MotorcycleInputComponent motorcycleInputComponent = (MotorcycleInputComponent)obj;
		if (motorcycleInputComponent == null)
		{
			return;
		}
		if (AutoNitrogenSettingEnable)
		{
			if (HasAutoNitrogenTag)
			{
				SetAutoMovingState(EMotorcycleAutoMovingState.AutoNitrogen, 1f, isStart);
				return;
			}
			MotorcycleInputComponent.NitroBoostInfo nitroBoostInfo = motorcycleInputComponent.GetNitroBoostInfo();
			if (nitroBoostInfo != null)
			{
				double duration = nitroBoostInfo.GetDuration();
				double currentTime = nitroBoostInfo.GetCurrentTime();
				if (currentTime > 0.0)
				{
					SetAutoMovingState(EMotorcycleAutoMovingState.Nitrogen, (float)(currentTime / duration), isStart);
					return;
				}
			}
		}
		if (AutoAcceleratorSettingEnable)
		{
			if (HasAutoAcceleratorTag)
			{
				SetAutoMovingState(EMotorcycleAutoMovingState.AutoAccelerator, 1f, isStart);
				return;
			}
			MotorcycleInputComponent.HoldThrottleInfo holdThrottleInfo = motorcycleInputComponent.GetHoldThrottleInfo();
			if (holdThrottleInfo != null)
			{
				double duration2 = holdThrottleInfo.GetDuration();
				double currentTime2 = holdThrottleInfo.GetCurrentTime();
				if (currentTime2 > 0.0)
				{
					SetAutoMovingState(EMotorcycleAutoMovingState.Accelerator, (float)currentTime2 / (float)duration2, isStart);
					return;
				}
			}
		}
		SetAutoMovingState(EMotorcycleAutoMovingState.None, 0f, isStart);
	}

	private void SetAutoMovingState(EMotorcycleAutoMovingState state, float percent = 0f, bool isStart = false)
	{
		if (AutoMovingItem == null)
		{
			return;
		}
		if (AutoMovingState == state)
		{
			if (AutoMovingState == EMotorcycleAutoMovingState.Nitrogen)
			{
				AutoMovingItem.SetPercentNitrogen(percent);
			}
			else if (AutoMovingState == EMotorcycleAutoMovingState.Accelerator)
			{
				AutoMovingItem.SetPercentAccelerator(percent);
			}
			return;
		}
		AutoMovingState = state;
		if (state == EMotorcycleAutoMovingState.None)
		{
			AutoMovingItem.SetVisible(bVisible: false);
			if (!isStart)
			{
				RefreshVisible();
			}
			return;
		}
		AutoMovingItem.SetVisible(bVisible: true);
		bool flag = state == EMotorcycleAutoMovingState.AutoNitrogen || state == EMotorcycleAutoMovingState.Nitrogen;
		AutoMovingItem.SetNitrogen(flag);
		if (flag)
		{
			AutoMovingItem.SetPercentNitrogen(percent);
		}
		else
		{
			AutoMovingItem.SetPercentAccelerator(percent);
		}
		if (!isStart)
		{
			RefreshVisible();
		}
	}

	private void DestroyAutoMoving()
	{
		ClearMotorcycleTagTask();
		MotorcycleEntityHandle = null;
		MotorcycleTagComponent = null;
	}

	public MotorcycleStrengthItem()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
	}
}
