using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FlyStrengthItemForQingXiao : StrengthItemBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlyStrengthItemForQingXiao _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Expected Obj, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Expected Obj, but got Unknown
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlyStrengthItemForQingXiao CS_0024_003C_003E8__locals11 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e6;
				}
				CS_0024_003C_003E8__locals11.StopTweenAnim(7);
				CS_0024_003C_003E8__locals11.PlayTweenAnim(8);
				if (CS_0024_003C_003E8__locals11.CloseAnimPromise == null)
				{
					CS_0024_003C_003E8__locals11.DestroyCloseAnimTimer();
					CS_0024_003C_003E8__locals11.CloseAnimPromise = new CustomPromise();
					CS_0024_003C_003E8__locals11.CloseAnimTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						CS_0024_003C_003E8__locals11.CloseAnimTimer = null;
						if (CS_0024_003C_003E8__locals11.CloseAnimPromise != null)
						{
							CS_0024_003C_003E8__locals11.CloseAnimPromise.SetResult();
							CS_0024_003C_003E8__locals11.CloseAnimPromise = null;
						}
					}), 250f, CloseAnimTimerStat, (string)null, true, 1f);
					UniTask promise = CS_0024_003C_003E8__locals11.CloseAnimPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_00e6;
				}
				Log.Instance.Warn((ELogModule)170, (ELogAuthor)17, "重复隐藏清宵翱翔体力条", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00e6:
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

	private const int CLOSE_ANIM_TIME = 250;

	private const int PRELOAD_SINGLE_STRENGTH_ITEM_COUNT = 3;

	protected EAttributeType StrengthAttributeId = (EAttributeType)66;

	protected EAttributeType MaxStrengthAttributeId = (EAttributeType)65;

	private bool IsNormalState = true;

	private bool IsFullState = true;

	protected bool IsFlying;

	protected bool IsSpeedUp;

	protected bool IsLock;

	private float LowEndurancePercent;

	private float SingleStrengthValue;

	private int MaxSingleStrengthItemCount = 1;

	private float TailSpeed = 0.1f;

	private readonly List<UUIItem> StrengthSingleLineActorList = new List<UUIItem>();

	private float StrengthCurrentValue;

	private float MaxStrengthCurrentValue;

	private float TailStrengthCurrentValue;

	private TimerHandle? CloseAnimTimer;

	private CustomPromise? CloseAnimPromise;

	[StaticVariableRuleIgnore]
	private static readonly Stat CloseAnimTimerStat = Stat.Create("StrengthCloseAnim", "", "");

	protected override string GetResourceId()
	{
		return "UiItem_EnergyFly";
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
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
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		for (int i = 0; i < 3; i++)
		{
			AddSingleStrengthItem(i == 0);
		}
		LowEndurancePercent = (float)ConfigCommonParamById.GetIntConfig("LowEndurancePercent").GetValueOrDefault() / 10000f;
		SingleStrengthValue = ConfigCommonParamById.GetIntConfig("FlySingleStrengthValue").GetValueOrDefault();
		MaxSingleStrengthItemCount = ConfigCommonParamById.GetIntConfig("FlyMaxSingleStrengthItemCount") ?? 1;
		TailSpeed = (float)ConfigCommonParamById.GetIntConfig("FlyTailSpeed").GetValueOrDefault() * (float)TimeUtil.Instance.Millisecond;
		InitTweenAnim(7);
		InitTweenAnim(8);
		base.OnStart();
		RefreshStrengthPercent(bForce: true);
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		StopTweenAnim(8);
		PlayTweenAnim(7);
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
		base.OnBeforeDestroy();
	}

	public override void Tick(float delta)
	{
		if (GetUiVisible() && !(TailStrengthCurrentValue <= StrengthCurrentValue))
		{
			TailStrengthCurrentValue -= delta * TailSpeed;
			UpdateTailProgress();
		}
	}

	protected override void OnAddEntityEvents()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (RoleData == null)
		{
			return;
		}
		ref Nullable roleConfig = ref RoleData.RoleConfig;
		if (!roleConfig.HasValue)
		{
			return;
		}
		RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
		if (valueOrDefault.Id == 1413)
		{
			BaseTagComponent gameplayTagComponent = RoleData.GameplayTagComponent;
			if (gameplayTagComponent != null)
			{
				ListenForTagAddOrRemove(gameplayTagComponent, GameplayTagDefine.EGameplayTagId["角色.R2T1QingxiaoMd10011.御剑飞行能量.显示"], OnFlyStrengthTagChanged);
				ListenForTagAddOrRemove(gameplayTagComponent, GameplayTagDefine.EGameplayTagId["角色.R2T1QingxiaoMd10011.御剑飞行能量.冲刺"], OnBaseSpeedUpTagChanged);
				ListenForTagAddOrRemove(gameplayTagComponent, GameplayTagDefine.EGameplayTagId["角色.R2T1QingxiaoMd10011.御剑飞行能量.锁定"], OnLockTagChanged);
				ListenForAttributeChanged(StrengthAttributeId, OnStrengthChanged);
				ListenForAttributeChanged(MaxStrengthAttributeId, OnStrengthMaxChanged);
			}
		}
	}

	protected override void OnRefreshRoleData()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (RoleData == null)
		{
			return;
		}
		ref Nullable roleConfig = ref RoleData.RoleConfig;
		if (roleConfig.HasValue)
		{
			RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
			if (valueOrDefault.Id == 1413)
			{
				IsFlying = RoleData.GameplayTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1QingxiaoMd10011.御剑飞行能量.显示"]) ?? false;
				IsSpeedUp = RoleData.GameplayTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1QingxiaoMd10011.御剑飞行能量.冲刺"]) ?? false;
				IsLock = RoleData.GameplayTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1QingxiaoMd10011.御剑飞行能量.锁定"]) ?? false;
				RefreshSpeedUp();
				RefreshLockState();
				RefreshVisible();
				RefreshStrengthPercent();
				return;
			}
		}
		IsFlying = false;
		IsFullState = true;
		RefreshVisible();
	}

	protected override void OnEnableByHighPriority(bool b)
	{
		RefreshVisible();
	}

	private void OnStrengthChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		RefreshStrengthPercent();
	}

	private void OnStrengthMaxChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		RefreshStrengthPercent();
	}

	protected void OnFlyStrengthTagChanged(int tagId, bool tagExists)
	{
		if (IsFlying != tagExists)
		{
			IsFlying = tagExists;
			RefreshVisible();
		}
	}

	protected void OnBaseSpeedUpTagChanged(int tagId, bool tagExists)
	{
		if (IsSpeedUp != tagExists)
		{
			IsSpeedUp = tagExists;
			RefreshSpeedUp();
		}
	}

	protected void OnLockTagChanged(int tagId, bool tagExists)
	{
		if (IsLock != tagExists)
		{
			IsLock = tagExists;
			RefreshLockState();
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
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		BaseAttributeComponent baseAttributeComponent = RoleData?.AttributeComponent;
		if (baseAttributeComponent == null)
		{
			return;
		}
		float currentValue = baseAttributeComponent.GetCurrentValue(StrengthAttributeId);
		float currentValue2 = baseAttributeComponent.GetCurrentValue(MaxStrengthAttributeId);
		bool flag = currentValue != StrengthCurrentValue;
		if (flag)
		{
			StrengthCurrentValue = currentValue;
			if (IsSpeedUp && TailStrengthCurrentValue < StrengthCurrentValue)
			{
				TailStrengthCurrentValue = StrengthCurrentValue;
			}
		}
		if (currentValue2 != MaxStrengthCurrentValue)
		{
			flag = true;
			MaxStrengthCurrentValue = currentValue2;
			RefreshSingleStrengthItemVisible(currentValue2);
		}
		if (flag)
		{
			GetSprite(1).SetFillAmount(currentValue / currentValue2);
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
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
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
			UUIItem val2 = val;
			FRotator val3 = new FRotator(0f, num3, 0f);
			val2.SetUIRelativeRotation(ref val3);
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

	protected void RefreshVisible()
	{
		bool flag = (IsFlying || !IsFullState) && EnableByHighPriority;
		if (TargetActive != flag)
		{
			SetActive(flag);
		}
	}

	protected void RefreshSpeedUp()
	{
		UUISprite sprite = GetSprite(0);
		UUIItem item = GetItem(5);
		if (!IsSpeedUp)
		{
			TailStrengthCurrentValue = 0f;
			((UUIItem)sprite).SetUIActive(false);
			item.SetUIActive(false);
			return;
		}
		if (TailStrengthCurrentValue == 0f)
		{
			TailStrengthCurrentValue = StrengthCurrentValue;
		}
		UpdateTailProgress();
		((UUIItem)sprite).SetUIActive(true);
		item.SetUIActive(true);
	}

	private void UpdateTailProgress()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		UUISprite? sprite = GetSprite(0);
		UUIItem item = GetItem(5);
		sprite.SetFillAmount(TailStrengthCurrentValue / MaxStrengthCurrentValue);
		float num = 360f * (StrengthCurrentValue / MaxStrengthCurrentValue);
		FRotator val = new FRotator(0f, num, 0f);
		item.SetUIRelativeRotation(ref val);
	}

	protected void RefreshLockState()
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

	public FlyStrengthItemForQingXiao()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
	}
}
