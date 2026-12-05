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

public class SpecialEnergyBarQianXiao : SpecialEnergyBarBase
{
	private enum EState
	{
		Normal,
		StayInAir,
		Special
	}

	private enum EChildType
	{
		EnergyBar,
		SlotBarItem,
		SlotBarPoint,
		BarItemNormal,
		BarTextureNormal,
		BarItemAir,
		BarTextureAir,
		BarItemSpecial,
		BarTextureSpecialLeft,
		BarTextureSpecialRight,
		GearActiveTexture,
		GearItem,
		BarPointItem,
		AniGearActive,
		AniGear,
		AniAirState,
		AniNormalState,
		AniSpecialState,
		AniRestore,
		AniWarning,
		AniStart,
		GlowItem,
		GlowSlider,
		GlowBarTexture,
		GlowBar2Texture
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarQianXiao _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarQianXiao specialEnergyBarQianXiao = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0163;
					}
					specialEnergyBarQianXiao.BarItem = new SpecialEnergyBarQianXiaoSlot();
					specialEnergyBarQianXiao.BarItem.InitData(specialEnergyBarQianXiao.RoleData, specialEnergyBarQianXiao.Config);
					specialEnergyBarQianXiao.BarItem.ForceHideBottomLine = true;
					specialEnergyBarQianXiao.BarItem.GlowItem = specialEnergyBarQianXiao.GetItem(21);
					specialEnergyBarQianXiao.BarItem.GlowSlider = specialEnergyBarQianXiao.GetSlider(22);
					specialEnergyBarQianXiao.BarItem.SetPointItem(specialEnergyBarQianXiao.GetItem(12));
					specialEnergyBarQianXiao.BarItem.SetGearItem(specialEnergyBarQianXiao.GetItem(11));
					val2 = specialEnergyBarQianXiao.LoadCurve("/Game/Aki/UI/UIResources/UiFight/Curve/EnergyBar/Qianxiao/GearRollbackCurve.GearRollbackCurve").GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitBarItem_003Ed__19>(ref val2, ref this);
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
				UniTask val3 = specialEnergyBarQianXiao.BarItem.InitByActorAsync(((UActorComponent)specialEnergyBarQianXiao.GetItem(1)).GetOwner());
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__19>(ref val, ref this);
					return;
				}
				goto IL_0163;
				IL_0163:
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
	private struct _003CLoadCurve_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SpecialEnergyBarQianXiao _003C_003E4__this;

		public string path;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					SpecialEnergyBarQianXiao specialEnergyBarQianXiao = _003C_003E4__this;
					string path = this.path;
					UniTaskCompletionSource<bool> promise = new UniTaskCompletionSource<bool>();
					ResourceSystem.Instance.LoadAsync<UCurveFloat>(path, (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
					{
						if (curve != null)
						{
							specialEnergyBarQianXiao.BarItem?.SetGearRollbackCurve(curve);
							promise.TrySetResult(true);
						}
						else
						{
							Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "千咲能量条曲线加载失败", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
							promise.TrySetResult(false);
						}
					}), 100, "js_undefined");
					val = promise.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadCurve_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarQianXiao _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarQianXiao specialEnergyBarQianXiao = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = specialEnergyBarQianXiao.InitBarItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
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

	[StaticVariableRuleIgnore]
	private static readonly int StayInAirTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1QianxiaMd10011.状态标识.特殊闪避可用"];

	[StaticVariableRuleIgnore]
	private static readonly int SpecialTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1QianxiaMd10011.状态标识.电锯状态"];

	[StaticVariableRuleIgnore]
	private static readonly int SpecialEnableTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1QianxiaMd10011.状态标识.剪刀E可用"];

	private const string CURVE_PATH = "/Game/Aki/UI/UIResources/UiFight/Curve/EnergyBar/Qianxiao/GearRollbackCurve.GearRollbackCurve";

	private readonly FColor BarDefaultColor = new FColor(byte.MaxValue, (byte)133, (byte)246, byte.MaxValue);

	private SpecialEnergyBarQianXiaoSlot? BarItem;

	private EState CurState;

	private bool IsSpecialStateEnable;

	private bool IsPlayWarnAnim;

	private float WarningAnimPercent = 0.5f;

	protected override void OnRegisterComponent()
	{
		int num = 25;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUITexture));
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
		num2++;
		span[num2] = (22, typeof(UUISliderComponent));
		num2++;
		span[num2] = (23, typeof(UUITexture));
		num2++;
		span[num2] = (24, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		AttributeId = (EAttributeType)64;
		MaxAttributeId = (EAttributeType)63;
		SpecialEnergyBarInfo? config = Config;
		float? num = ((config != null) ? ListExtensions.GetValueOrNull<float>((IReadOnlyList<float>)config.ExtraFloatParams, 0) : ((float?)null));
		if (num.HasValue)
		{
			WarningAnimPercent = num.Value;
		}
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(StayInAirTagId, OnStayInAirTagChange);
		ListenForTagAddOrRemoveChanged(SpecialTagId, OnSpecialTagChange);
		ListenForTagAddOrRemoveChanged(SpecialEnableTagId, OnSpecialEnableTagChange);
	}

	private void OnStayInAirTagChange(int tagId, bool tagExist)
	{
		SetState(tagExist ? EState.StayInAir : EState.Normal);
	}

	private void OnSpecialTagChange(int tagId, bool tagExist)
	{
		SetState(tagExist ? EState.Special : EState.Normal);
	}

	private void OnSpecialEnableTagChange(int tagId, bool tagExist)
	{
		SetSpecialStateEnable(tagExist);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__19))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(13);
		InitTweenAnim(14);
		InitTweenAnim(15);
		InitTweenAnim(16);
		InitTweenAnim(17);
		InitTweenAnim(18);
		InitTweenAnim(19);
		InitTweenAnim(20);
		UUIItem? item = GetItem(21);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RefreshState(isStart: true);
		OnBarPercentChanged();
	}

	protected override void ClearAllTweenAnim()
	{
		StopTweenAnim(19);
		base.ClearAllTweenAnim();
	}

	protected override void OnBarPercentChanged()
	{
		float curPercent = PercentMachine.GetCurPercent();
		switch (CurState)
		{
		case EState.Normal:
		{
			UUITexture? texture6 = GetTexture(4);
			if (texture6 != null)
			{
				texture6.SetFillAmount(curPercent);
			}
			break;
		}
		case EState.StayInAir:
		{
			UUITexture? texture3 = GetTexture(6);
			if (texture3 != null)
			{
				texture3.SetFillAmount(curPercent);
			}
			UUITexture? texture4 = GetTexture(23);
			if (texture4 != null)
			{
				texture4.SetFillAmount(curPercent);
			}
			UUITexture? texture5 = GetTexture(24);
			if (texture5 != null)
			{
				texture5.SetFillAmount(curPercent);
			}
			break;
		}
		case EState.Special:
		{
			UUITexture? texture = GetTexture(8);
			if (texture != null)
			{
				texture.SetFillAmount(curPercent);
			}
			UUITexture? texture2 = GetTexture(9);
			if (texture2 != null)
			{
				texture2.SetFillAmount(curPercent);
			}
			break;
		}
		}
	}

	protected override void OnBeforeHide()
	{
		BarItem?.StopCoolDownState();
	}

	private void RefreshState(bool isStart = false)
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(SpecialTagId))
		{
			SetState(EState.Special, isStart);
		}
		else
		{
			BaseTagComponent? tagComponent2 = TagComponent;
			if (tagComponent2 != null && tagComponent2.HasTag(StayInAirTagId))
			{
				SetState(EState.StayInAir, isStart);
			}
			else
			{
				SetState(EState.Normal, isStart);
			}
		}
		if (isStart)
		{
			BaseTagComponent? tagComponent3 = TagComponent;
			if (tagComponent3 != null && tagComponent3.HasTag(SpecialEnableTagId))
			{
				SetSpecialStateEnable(enable: true);
			}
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
		if (curState == EState.Special && state != EState.Special)
		{
			StopTweenAnim(20);
			PlayTweenAnim(18);
			BarItem?.SetState(SpecialEnergyBarQianXiaoSlot.ESlotState.CoolDown);
			SetSpecialStateEnable(enable: false);
		}
		switch (CurState)
		{
		case EState.Normal:
		{
			UUIItem? item7 = GetItem(3);
			if (item7 != null)
			{
				item7.SetUIActive(true);
			}
			UUIItem? item8 = GetItem(5);
			if (item8 != null)
			{
				item8.SetUIActive(false);
			}
			UUIItem? item9 = GetItem(7);
			if (item9 != null)
			{
				item9.SetUIActive(false);
			}
			PlayTweenAnim(16);
			break;
		}
		case EState.StayInAir:
		{
			UUIItem? item4 = GetItem(3);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			UUIItem? item5 = GetItem(5);
			if (item5 != null)
			{
				item5.SetUIActive(true);
			}
			UUIItem? item6 = GetItem(7);
			if (item6 != null)
			{
				item6.SetUIActive(false);
			}
			PlayTweenAnim(15);
			break;
		}
		case EState.Special:
		{
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UUIItem? item3 = GetItem(7);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			PlayTweenAnim(17);
			PlayTweenAnim(20);
			BarItem?.SetState(SpecialEnergyBarQianXiaoSlot.ESlotState.Special);
			break;
		}
		}
		OnBarPercentChanged();
	}

	private void SetSpecialStateEnable(bool enable)
	{
		if (IsSpecialStateEnable == enable)
		{
			return;
		}
		if (enable)
		{
			SpecialEnergyBarQianXiaoSlot? barItem = BarItem;
			if (barItem == null || !barItem.IsInSlotState(SpecialEnergyBarQianXiaoSlot.ESlotState.CoolDown))
			{
				IsSpecialStateEnable = true;
				BarItem?.SetFullEffectEnable(enable: true);
				PlayTweenAnim(13);
				return;
			}
		}
		if (!enable && CurState != EState.Special)
		{
			IsSpecialStateEnable = false;
			BarItem?.SetFullEffectEnable(enable: false);
			PlayTweenAnim(14);
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItem?.Tick(delta);
		if (CurState == EState.StayInAir && PercentMachine.GetCurPercent() < WarningAnimPercent)
		{
			PlayWarnAnim(bPlay: true);
		}
		else
		{
			PlayWarnAnim(bPlay: false);
		}
	}

	private void PlayWarnAnim(bool bPlay)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (IsPlayWarnAnim == bPlay)
		{
			return;
		}
		IsPlayWarnAnim = bPlay;
		if (bPlay)
		{
			PlayTweenAnim(19);
			return;
		}
		StopTweenAnim(19);
		UUITexture? texture = GetTexture(6);
		if (texture != null)
		{
			((UUIItem)texture).SetColor(BarDefaultColor);
		}
		UUITexture? texture2 = GetTexture(24);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetAlpha(1f);
		}
	}

	[AsyncStateMachine(typeof(_003CLoadCurve_003Ed__29))]
	private UniTask<bool> LoadCurve(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCurve_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCurve_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public SpecialEnergyBarQianXiao()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
	}
}
