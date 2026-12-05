using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarLuXi : SpecialEnergyBarBase
{
	private enum EChildType
	{
		NormalItem,
		NormalFullLightItem,
		NormalLightItem,
		NormalActivateItem,
		SlotBarItemNormal,
		RedItem,
		SlotBarItemRed,
		RedExtraBarSprite,
		TexLineFlow,
		NiaMax,
		NiaGlitchS,
		NiaLightItem,
		NiaGlitchBig,
		AnimActivate,
		AnimNormalFull,
		AnimRed,
		AnimBackNormal
	}

	private enum EState
	{
		Normal,
		NormalActivate,
		RedOverclock,
		RedWeak
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarLuXi _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarLuXi specialEnergyBarLuXi = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0159;
					}
					specialEnergyBarLuXi.BarItemRed = new SpecialEnergyBarLuXiSlot();
					specialEnergyBarLuXi.BarItemRed.InitData(specialEnergyBarLuXi.RoleData, specialEnergyBarLuXi.RedConfig);
					specialEnergyBarLuXi.BarItemRed.ForbidFullEffect = true;
					specialEnergyBarLuXi.BarItemRed.ForceHideBottomLine = true;
					val2 = specialEnergyBarLuXi.BarItemRed.InitByActorAsync(((UActorComponent)specialEnergyBarLuXi.GetItem(6)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__41>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				specialEnergyBarLuXi.BarItemNormal = new SpecialEnergyBarLuXiSlot();
				specialEnergyBarLuXi.BarItemNormal.InitData(specialEnergyBarLuXi.RoleData, specialEnergyBarLuXi.Config);
				specialEnergyBarLuXi.BarItemNormal.ForceHideBottomLine = true;
				val2 = specialEnergyBarLuXi.BarItemNormal.InitByActorAsync(((UActorComponent)specialEnergyBarLuXi.GetItem(4)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__41>(ref val, ref this);
					return;
				}
				goto IL_0159;
				IL_0159:
				val.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarLuXi _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarLuXi specialEnergyBarLuXi = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[1] { specialEnergyBarLuXi.InitBarItem() });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__40>(ref val2, ref this);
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

	private const int RedConfigId = 151101;

	private const string LineFlowDensityCurve = "Curve_LIneFlow01_Luxi";

	private const string LineFlowIntensityCurve = "Curve_LIneFlow02_Luxi";

	private const float LineFlowAnimDuration = 2000f;

	private const float LineFlowAnimTriggerInterval = 2000f;

	private static readonly int NormalActivateTag = GameplayTagDefine.EGameplayTagId["角色.R2T1LucyMd10011.黑客效果.跟踪同步"];

	private static readonly int NormalActivateTag2 = GameplayTagDefine.EGameplayTagId["角色.R2T1LucyMd10011.状态标识.黑客E可用"];

	private static readonly int RedOverclockTag = GameplayTagDefine.EGameplayTagId["角色.R2T1LucyMd10011.状态标识.强化重击印记"];

	private static readonly int RedWeakTag = GameplayTagDefine.EGameplayTagId["角色.R2T1LucyMd10011.状态标识.烧血警告"];

	private SpecialEnergyBarInfo? RedConfig;

	private SpecialEnergyBarLuXiSlot? BarItemRed;

	private SpecialEnergyBarLuXiSlot? BarItemNormal;

	private bool IsNormalActivate;

	private bool IsNormalActivate2;

	private bool IsRedOverclock;

	private bool IsRedWeak;

	private bool StateDirty;

	private EState CurState;

	private bool IsFullPercent;

	private readonly SpecialEnergyBarPercentMachinePro WeakPercentMachine = new SpecialEnergyBarPercentMachinePro();

	private readonly FName NameDensityU = FNameUtil.GetDynamicFName("密度U").Value;

	private readonly FName NameIntensityU = FNameUtil.GetDynamicFName("强度U").Value;

	private UCurveFloat? LineFlowDensityCurveAsset;

	private UCurveFloat? LineFlowIntensityCurveAsset;

	private float LineFlowAnimElapsed = 2000f;

	private float LineFlowAnimTriggerCd = 2000f;

	private float LastBarPercent;

	protected override void OnRegisterComponent()
	{
		int num = 17;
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
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUINiagara));
		num2++;
		span[num2] = (10, typeof(UUINiagara));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUINiagara));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		RedConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(151101);
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(NormalActivateTag, OnNormalActivateTagChange);
		ListenForTagAddOrRemoveChanged(NormalActivateTag2, OnNormalActivateTagChange2);
		ListenForTagAddOrRemoveChanged(RedOverclockTag, OnRedOverclockTagChange);
		ListenForTagAddOrRemoveChanged(RedWeakTag, OnRedWeakTagChange);
		ListenForAttributeChanged((EAttributeType)64, WeakAttributeChanged);
		ListenForAttributeChanged((EAttributeType)63, WeakAttributeChanged);
	}

	protected override void RemoveEvents()
	{
		base.RemoveEvents();
		RemoveListenAttributeChanged((EAttributeType)64, WeakAttributeChanged);
		RemoveListenAttributeChanged((EAttributeType)63, WeakAttributeChanged);
	}

	private void OnNormalActivateTagChange(int tagId, bool tagExist)
	{
		IsNormalActivate = tagExist;
		StateDirty = true;
	}

	private void OnNormalActivateTagChange2(int tagId, bool tagExist)
	{
		IsNormalActivate2 = tagExist;
		StateDirty = true;
	}

	private void OnRedOverclockTagChange(int tagId, bool tagExist)
	{
		IsRedOverclock = tagExist;
		StateDirty = true;
	}

	private void OnRedWeakTagChange(int tagId, bool tagExist)
	{
		IsRedWeak = tagExist;
		StateDirty = true;
	}

	private void WeakAttributeChanged(EAttributeType attributeId, float curValue, float maxValue)
	{
		OnWeakAttributeChanged();
	}

	protected void OnWeakAttributeChanged()
	{
		if (AttributeComponent != null)
		{
			float currentValue = AttributeComponent.GetCurrentValue((EAttributeType)64);
			float currentValue2 = AttributeComponent.GetCurrentValue((EAttributeType)63);
			float targetPercent = 0f;
			if (currentValue2 > 0f)
			{
				targetPercent = currentValue / currentValue2;
			}
			WeakPercentMachine.SetTargetPercent(targetPercent);
			OnWeakPercentChanged();
		}
	}

	protected void OnWeakPercentChanged()
	{
		float curPercent = WeakPercentMachine.GetCurPercent();
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			sprite.SetFillAmount(curPercent);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__40))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__41))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		WeakPercentMachine.Duration = RedConfig.ExtraFloatParams[0] * 1000f;
		LineFlowDensityCurveAsset = ResourceSystem.Instance.Load<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("Curve_LIneFlow01_Luxi"), "js_undefined");
		LineFlowIntensityCurveAsset = ResourceSystem.Instance.Load<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("Curve_LIneFlow02_Luxi"), "js_undefined");
		InitTweenAnim(13);
		InitTweenAnim(14);
		InitTweenAnim(15);
		InitTweenAnim(16);
		LastBarPercent = PercentMachine.GetCurPercent();
		RefreshLineFlowMaterial(0f);
		IsNormalActivate = TagComponent?.HasTag(NormalActivateTag) ?? false;
		IsNormalActivate2 = TagComponent?.HasTag(NormalActivateTag2) ?? false;
		IsRedWeak = TagComponent?.HasTag(RedWeakTag) ?? false;
		IsRedOverclock = TagComponent?.HasTag(RedOverclockTag) ?? false;
		RefreshState(isStart: true);
		OnWeakAttributeChanged();
	}

	protected override void OnBarPercentChanged()
	{
		base.OnBarPercentChanged();
		float curPercent = PercentMachine.GetCurPercent();
		bool flag = curPercent > LastBarPercent;
		bool flag2 = curPercent >= 1f;
		if (IsFullPercent != flag2)
		{
			IsFullPercent = flag2;
			RefreshLineFlowVisible();
			RefreshNormalLightItem();
			RefreshNiaMax();
			if (CurState == EState.Normal)
			{
				PlayTweenAnim(14);
			}
		}
		if (((CurState == EState.NormalActivate) & flag) && !IsFullPercent)
		{
			TryPlayLineFlowGrowAnim();
		}
		LastBarPercent = curPercent;
	}

	private void RefreshState(bool isStart = false)
	{
		if (IsRedWeak)
		{
			SetState(EState.RedWeak, isStart);
		}
		else if (IsRedOverclock)
		{
			SetState(EState.RedOverclock, isStart);
		}
		else if (IsNormalActivate || IsNormalActivate2)
		{
			SetState(EState.NormalActivate, isStart);
		}
		else
		{
			SetState(EState.Normal, isStart);
		}
	}

	private void SetState(EState state, bool isStart = false)
	{
		if (state == CurState && !isStart)
		{
			return;
		}
		EState curState = CurState;
		CurState = state;
		switch (CurState)
		{
		case EState.Normal:
		{
			UUIItem? item7 = GetItem(0);
			if (item7 != null)
			{
				item7.SetUIActive(true);
			}
			UUIItem? item8 = GetItem(5);
			if (item8 != null)
			{
				item8.SetUIActive(false);
			}
			UUIItem? item9 = GetItem(3);
			if (item9 != null)
			{
				item9.SetUIActive(false);
			}
			RefreshLineFlowVisible();
			RefreshNormalLightItem();
			if (!isStart && curState != EState.Normal && curState != EState.NormalActivate)
			{
				PlayTweenAnim(16);
			}
			break;
		}
		case EState.NormalActivate:
		{
			UUIItem? item4 = GetItem(0);
			if (item4 != null)
			{
				item4.SetUIActive(true);
			}
			UUIItem? item5 = GetItem(5);
			if (item5 != null)
			{
				item5.SetUIActive(false);
			}
			UUIItem? item6 = GetItem(3);
			if (item6 != null)
			{
				item6.SetUIActive(true);
			}
			RefreshLineFlowVisible();
			RefreshNormalLightItem();
			if (!isStart)
			{
				if (curState != EState.Normal && curState != EState.NormalActivate)
				{
					PlayTweenAnim(16);
				}
				PlayTweenAnim(14);
				TryPlayLineFlowGrowAnim();
			}
			break;
		}
		case EState.RedOverclock:
		{
			UUIItem? item10 = GetItem(0);
			if (item10 != null)
			{
				item10.SetUIActive(false);
			}
			UUIItem? item11 = GetItem(5);
			if (item11 != null)
			{
				item11.SetUIActive(true);
			}
			UUIItem? item12 = GetItem(11);
			if (item12 != null)
			{
				item12.SetUIActive(true);
			}
			UUINiagara? uiNiagara3 = GetUiNiagara(12);
			if (uiNiagara3 != null)
			{
				((UUIItem)uiNiagara3).SetUIActive(false);
			}
			RefreshNiaMax();
			if (!isStart && curState != EState.RedOverclock && curState != EState.RedWeak)
			{
				PlayTweenAnim(15);
			}
			break;
		}
		case EState.RedWeak:
		{
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			UUIItem? item3 = GetItem(11);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUINiagara? uiNiagara = GetUiNiagara(12);
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetUIActive(true);
			}
			UUINiagara? uiNiagara2 = GetUiNiagara(9);
			if (uiNiagara2 != null)
			{
				((UUIItem)uiNiagara2).SetUIActive(false);
			}
			if (!isStart && curState != EState.RedOverclock && curState != EState.RedWeak)
			{
				PlayTweenAnim(15);
			}
			break;
		}
		}
	}

	private void RefreshNormalLightItem()
	{
		bool flag = false;
		if (CurState == EState.Normal)
		{
			flag = IsFullPercent;
		}
		else if (CurState == EState.NormalActivate)
		{
			flag = true;
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		BarItemNormal?.SetColorState(flag ? 1 : 0);
	}

	private void RefreshLineFlowVisible()
	{
		bool uIActive = CurState == EState.NormalActivate && !IsFullPercent;
		UUITexture? texture = GetTexture(8);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(uIActive);
		}
	}

	private void RefreshNiaMax()
	{
		UUINiagara? uiNiagara = GetUiNiagara(9);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(CurState == EState.RedOverclock && IsFullPercent);
		}
	}

	private void TryPlayLineFlowGrowAnim()
	{
		if (!(LineFlowAnimTriggerCd < 2000f))
		{
			LineFlowAnimTriggerCd = 0f;
			LineFlowAnimElapsed = 0f;
			RefreshLineFlowMaterial(0f);
			PlayTweenAnim(13);
		}
	}

	private void RefreshLineFlowMaterial(float elapsedTime)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(8);
		if (texture != null)
		{
			float num = elapsedTime / 1000f;
			UCurveFloat? lineFlowDensityCurveAsset = LineFlowDensityCurveAsset;
			float num2 = ((lineFlowDensityCurveAsset != null) ? lineFlowDensityCurveAsset.GetFloatValue(num) : 0f);
			UCurveFloat? lineFlowIntensityCurveAsset = LineFlowIntensityCurveAsset;
			float num3 = ((lineFlowIntensityCurveAsset != null) ? lineFlowIntensityCurveAsset.GetFloatValue(num) : 0f);
			((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(NameDensityU, num2);
			((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(NameIntensityU, num3);
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItemRed?.Tick(delta);
		BarItemNormal?.Tick(delta);
		if (StateDirty)
		{
			RefreshState();
			StateDirty = false;
		}
		if (WeakPercentMachine.Update(delta))
		{
			OnWeakPercentChanged();
		}
		if (LineFlowAnimTriggerCd < 2000f)
		{
			LineFlowAnimTriggerCd = Math.Min(LineFlowAnimTriggerCd + delta, 2000f);
		}
		if (LineFlowAnimElapsed < 2000f)
		{
			LineFlowAnimElapsed = Math.Min(LineFlowAnimElapsed + delta, 2000f);
			RefreshLineFlowMaterial(LineFlowAnimElapsed);
		}
	}

	public SpecialEnergyBarLuXi()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
	}
}
