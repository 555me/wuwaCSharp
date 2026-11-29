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

public class SpecialEnergyBarSuisui : SpecialEnergyBarBase
{
	private enum EChildType
	{
		PnlState01,
		BarSlotState01,
		PnlState02,
		BarSlotState02,
		AnimState01To02,
		AnimState02To01,
		AnimState01ToFull,
		AnimState01ToNotFull,
		AnimState2Zero,
		AnimState2OneThird,
		AnimState2TwoThird,
		AnimState2Full,
		AniState2ZeroToOneThird,
		AniState2OneToTwoThird,
		AniState2TwoThirdToFull,
		AnimState02R,
		AnimState02NotR,
		AnimWarning
	}

	private enum EState
	{
		Normal,
		Enhanced
	}

	private enum EEnhancedEnergyState
	{
		ZeroToOneThird,
		OneThirdToTwoThird,
		TwoThirdToFull,
		Full
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarSuisui _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarSuisui specialEnergyBarSuisui = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarSuisui.BarItem = new SpecialEnergyBarSlot();
					specialEnergyBarSuisui.BarItem.ForceHideBottomLine = true;
					specialEnergyBarSuisui.BarItem.InitData(specialEnergyBarSuisui.RoleData, specialEnergyBarSuisui.Config);
					UniTask val = specialEnergyBarSuisui.BarItem.InitByActorAsync(((UActorComponent)specialEnergyBarSuisui.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__23>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitEnhancedStateBarItem_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarSuisui _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarSuisui specialEnergyBarSuisui = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b5;
				}
				if (specialEnergyBarSuisui.EnhancedStateConfig != null)
				{
					specialEnergyBarSuisui.EnhancedStateBarItem = new SpecialEnergyBarSuisuiEnhancedStateSlot();
					specialEnergyBarSuisui.EnhancedStateBarItem.ForceHideBottomLine = true;
					specialEnergyBarSuisui.EnhancedStateBarItem.InitData(specialEnergyBarSuisui.RoleData, specialEnergyBarSuisui.EnhancedStateConfig);
					UniTask val2 = specialEnergyBarSuisui.EnhancedStateBarItem.InitByActorAsync(((UActorComponent)specialEnergyBarSuisui.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitEnhancedStateBarItem_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_00b5;
				}
				goto end_IL_000e;
				IL_00b5:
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

		public SpecialEnergyBarSuisui _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarSuisui specialEnergyBarSuisui = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						specialEnergyBarSuisui.InitBarItem(),
						specialEnergyBarSuisui.InitEnhancedStateBarItem()
					});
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

	private const int EnhancedStateConfigId = 111002;

	private const EAttributeType EnhancedEnergyAttrId = (EAttributeType)64;

	private const EAttributeType EnhancedEnergyMaxAttrId = (EAttributeType)63;

	[StaticVariableRuleIgnore]
	private static readonly int EnhancedStateTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1SuisuiMd10011.形态.强化"];

	[StaticVariableRuleIgnore]
	private static readonly int UltStateTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1SuisuiMd10011.领域.领域生效中"];

	private SpecialEnergyBarInfo? EnhancedStateConfig;

	private SpecialEnergyBarSlot? BarItem;

	private SpecialEnergyBarSlot? EnhancedStateBarItem;

	private bool IsFull;

	private bool IsInUltState;

	private EState CurState;

	private EEnhancedEnergyState CurEnhancedEnergyState;

	private IActiveBuff? Buff;

	private int BuffHandle;

	private bool IsPlayWarnAnim;

	protected override void OnRegisterComponent()
	{
		int num = 18;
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
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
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
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		EnhancedStateConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(111002);
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(EnhancedStateTagId, OnEnhancedStateTagChanged);
		ListenForTagAddOrRemoveChanged(UltStateTagId, OnUltStateTagChanged);
		ListenForAttributeChanged((EAttributeType)64, OnEnhancedEnergyChanged);
	}

	protected override void RemoveEvents()
	{
		base.RemoveEvents();
		RemoveListenAttributeChanged((EAttributeType)64, OnEnhancedEnergyChanged);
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

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__23))]
	private UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitEnhancedStateBarItem_003Ed__24))]
	private UniTask InitEnhancedStateBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitEnhancedStateBarItem_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitEnhancedStateBarItem_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(4);
		InitTweenAnim(5);
		InitTweenAnim(6);
		InitTweenAnim(7);
		InitTweenAnim(8);
		InitTweenAnim(9);
		InitTweenAnim(10);
		InitTweenAnim(11);
		InitTweenAnim(12);
		InitTweenAnim(13);
		InitTweenAnim(14);
		InitTweenAnim(15);
		InitTweenAnim(16);
		InitTweenAnim(17);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
		RefreshState(isForced: true);
	}

	protected override void ClearAllTweenAnim()
	{
		StopTweenAnim(17);
		base.ClearAllTweenAnim();
	}

	private void OnEnhancedStateTagChanged(int tagId, bool tagExist)
	{
		SetState(tagExist ? EState.Enhanced : EState.Normal);
	}

	protected override void OnBarPercentChanged()
	{
		SetFullState();
	}

	private void OnEnhancedEnergyChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		SetEnhancedEnergyState(CalcEnhancedEnergyState(newValue));
	}

	private void OnUltStateTagChanged(int tagId, bool tagExist)
	{
		SetUltState(tagExist);
	}

	private void RefreshState(bool isForced = false)
	{
		bool flag = TagComponent?.HasTag(EnhancedStateTagId) ?? false;
		SetState(flag ? EState.Enhanced : EState.Normal, isForced);
	}

	private void RefreshEnergy(bool isForced = false)
	{
		if (CurState == EState.Enhanced)
		{
			RefreshEnhancedEnergyState(isForced);
		}
		else
		{
			SetFullState(isForced);
		}
	}

	private void RefreshEnhancedEnergyState(bool isForced = false)
	{
		float enhancedEnergy = AttributeComponent?.GetCurrentValue((EAttributeType)64) ?? 0f;
		SetEnhancedEnergyState(CalcEnhancedEnergyState(enhancedEnergy), isForced);
	}

	private void RefreshUltState(bool isForced = false)
	{
		bool isInUltState = TagComponent?.HasTag(UltStateTagId) ?? false;
		SetUltState(isInUltState, isForced);
	}

	private EEnhancedEnergyState CalcEnhancedEnergyState(float enhancedEnergy)
	{
		float num = AttributeComponent?.GetCurrentValue((EAttributeType)63) ?? 0f;
		if (num <= 0f)
		{
			return EEnhancedEnergyState.ZeroToOneThird;
		}
		float num2 = enhancedEnergy / num;
		if (num2 >= 1f)
		{
			return EEnhancedEnergyState.Full;
		}
		if (num2 >= 2f / 3f)
		{
			return EEnhancedEnergyState.TwoThirdToFull;
		}
		if (num2 >= 1f / 3f)
		{
			return EEnhancedEnergyState.OneThirdToTwoThird;
		}
		return EEnhancedEnergyState.ZeroToOneThird;
	}

	private void SetState(EState state, bool isForced = false)
	{
		if (CurState != state || isForced)
		{
			CurState = state;
			if (CurState == EState.Enhanced)
			{
				StopTweenAnim(5);
				PlayTweenAnim(4);
			}
			else
			{
				StopTweenAnim(4);
				PlayTweenAnim(5);
				PlayWarnAnim(bPlay: false);
			}
			RefreshEnergy(isForced: true);
			if (CurState == EState.Enhanced)
			{
				RefreshUltState(isForced: true);
			}
		}
	}

	private void SetFullState(bool isForced = false)
	{
		bool flag = PercentMachine.GetCurPercent() >= 1f;
		if (IsFull != flag || isForced)
		{
			IsFull = flag;
			if (flag)
			{
				StopTweenAnim(7);
				PlayTweenAnim(6);
			}
			else
			{
				StopTweenAnim(6);
				PlayTweenAnim(7);
			}
		}
	}

	private void SetEnhancedEnergyState(EEnhancedEnergyState state, bool isForced = false)
	{
		if (CurEnhancedEnergyState == state && !isForced)
		{
			return;
		}
		CurEnhancedEnergyState = state;
		switch (state)
		{
		case EEnhancedEnergyState.ZeroToOneThird:
			PlayTweenAnim(8);
			break;
		case EEnhancedEnergyState.OneThirdToTwoThird:
			PlayTweenAnim(9);
			if (!isForced)
			{
				PlayTweenAnim(12);
			}
			break;
		case EEnhancedEnergyState.TwoThirdToFull:
			PlayTweenAnim(10);
			if (!isForced)
			{
				PlayTweenAnim(13);
			}
			break;
		case EEnhancedEnergyState.Full:
			PlayTweenAnim(11);
			if (!isForced)
			{
				PlayTweenAnim(14);
			}
			break;
		}
	}

	private void SetUltState(bool isInUltState, bool isForced = false)
	{
		if (IsInUltState != isInUltState || isForced)
		{
			IsInUltState = isInUltState;
			if (isInUltState)
			{
				StopTweenAnim(16);
				PlayTweenAnim(15);
			}
			else
			{
				StopTweenAnim(15);
				PlayTweenAnim(16);
			}
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItem?.Tick(delta);
		EnhancedStateBarItem?.Tick(delta);
		if (CurState == EState.Normal)
		{
			PlayWarnAnim(bPlay: false);
			return;
		}
		if (Buff == null || BuffComponent?.GetBuffByHandle(BuffHandle) == null)
		{
			RefreshBuff();
		}
		if (Buff != null)
		{
			PlayWarnAnim(Buff.GetRemainDuration() < EnhancedStateConfig.ExtraFloatParams[0]);
		}
		else
		{
			PlayWarnAnim(bPlay: false);
		}
	}

	private void RefreshBuff()
	{
		if (EnhancedStateConfig != null && EnhancedStateConfig.BuffId != 0L)
		{
			Buff = BuffComponent?.GetBuffById(EnhancedStateConfig.BuffId);
			BuffHandle = Buff?.Handle ?? 0;
		}
		else
		{
			Buff = null;
			BuffHandle = 0;
		}
	}

	private void PlayWarnAnim(bool bPlay)
	{
		if (IsPlayWarnAnim == bPlay)
		{
			return;
		}
		IsPlayWarnAnim = bPlay;
		if (bPlay)
		{
			PlayTweenAnim(17);
			return;
		}
		StopTweenAnim(17);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
	}
}
