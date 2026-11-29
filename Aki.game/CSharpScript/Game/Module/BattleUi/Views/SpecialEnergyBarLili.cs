using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarLili : SpecialEnergyBarBase
{
	private enum EChildType
	{
		PnlStateA,
		BarSlotA,
		AnimUnicorn,
		PnlStateB,
		BarSlotB,
		AnimNightmare,
		AnimActiveIn,
		AnimActiveOut,
		AnimExchantIn,
		AnimExchantOut
	}

	private enum EForm
	{
		Light,
		Dark,
		Max
	}

	private enum EState
	{
		Normal,
		Active,
		Enhanced,
		Max
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItemDark_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarLili _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarLili specialEnergyBarLili = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarLili.BarItemDark = new SpecialEnergyBarSlot();
					specialEnergyBarLili.BarItemDark.InitData(specialEnergyBarLili.RoleData, specialEnergyBarLili.Config);
					UniTask val = specialEnergyBarLili.BarItemDark.InitByActorAsync(((UActorComponent)specialEnergyBarLili.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItemDark_003Ed__19>(ref val2, ref this);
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
	private struct _003CInitBarItemLight_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarLili _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarLili specialEnergyBarLili = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a6;
				}
				if (specialEnergyBarLili.ConfigLight != null)
				{
					specialEnergyBarLili.BarItemLight = new SpecialEnergyBarSlot();
					specialEnergyBarLili.BarItemLight.InitData(specialEnergyBarLili.RoleData, specialEnergyBarLili.ConfigLight);
					UniTask val2 = specialEnergyBarLili.BarItemLight.InitByActorAsync(((UActorComponent)specialEnergyBarLili.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItemLight_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_00a6;
				}
				goto end_IL_000e;
				IL_00a6:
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
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarLili _003C_003E4__this;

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
			SpecialEnergyBarLili specialEnergyBarLili = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						specialEnergyBarLili.InitBarItemLight(),
						specialEnergyBarLili.InitBarItemDark()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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

	private const int FORM_LIGHT_CONFIG_ID = 151201;

	[StaticVariableRuleIgnore]
	private static readonly int FormLightTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1LiliMd10011.逻辑标识.美梦标识"];

	[StaticVariableRuleIgnore]
	private static readonly int[] StateEnhancedTagIdList = new int[2]
	{
		GameplayTagDefine.EGameplayTagId["角色.R2T1LiliMd10011.技能标识.莉莉重击引导标识"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1LiliMd10011.技能标识.莉莉重击释放标识"]
	};

	private SpecialEnergyBarInfo? ConfigLight;

	private SpecialEnergyBarInfo? ConfigDark;

	private SpecialEnergyBarSlot? BarItemLight;

	private SpecialEnergyBarSlot? BarItemDark;

	private EForm CurForm = EForm.Max;

	private EState CurState = EState.Max;

	private TimerHandle? StateRefreshTimer;

	protected override void OnRegisterComponent()
	{
		int num = 10;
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
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		ConfigLight = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(151201);
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(FormLightTagId, OnFormTagChanged);
		int[] stateEnhancedTagIdList = StateEnhancedTagIdList;
		foreach (int tagId in stateEnhancedTagIdList)
		{
			ListenForTagAddOrRemoveChanged(tagId, OnStateEnhancedTagChanged);
		}
	}

	protected override void RemoveEvents()
	{
		base.RemoveEvents();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItemLight_003Ed__18))]
	private UniTask InitBarItemLight()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItemLight_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItemLight_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItemDark_003Ed__19))]
	private UniTask InitBarItemDark()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItemDark_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItemDark_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(2);
		InitTweenAnim(5);
		InitTweenAnim(6);
		InitTweenAnim(7);
		InitTweenAnim(8);
		InitTweenAnim(9);
		RefreshForm(isForced: true);
	}

	protected override void ClearAllTweenAnim()
	{
		base.ClearAllTweenAnim();
	}

	protected override void OnBeforeDestroy()
	{
		CancelStateRefresh();
		base.OnBeforeDestroy();
	}

	protected override void OnBarPercentChanged()
	{
		base.OnBarPercentChanged();
		RequestRefreshState();
	}

	private void OnFormTagChanged(int tagId, bool tagExist)
	{
		SetForm((!tagExist) ? EForm.Dark : EForm.Light);
	}

	private void OnStateEnhancedTagChanged(int tagId, bool tagExist)
	{
		RequestRefreshState();
	}

	private void RefreshForm(bool isForced = false)
	{
		bool flag = TagComponent?.HasTag(FormLightTagId) ?? false;
		SetForm((!flag) ? EForm.Dark : EForm.Light, isForced);
	}

	private void SetForm(EForm form, bool isForced = false)
	{
		if (CurForm != form || isForced)
		{
			CurForm = form;
			if (CurForm == EForm.Light)
			{
				StopTweenAnim(5);
				PlayTweenAnim(2);
			}
			else
			{
				StopTweenAnim(2);
				PlayTweenAnim(5);
			}
			CancelStateRefresh();
			RefreshStateImmediately(isForced: true);
		}
	}

	private void RequestRefreshState()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		if (StateRefreshTimer == null || !TimerSystem.GameplayTimeInstance.Has(StateRefreshTimer))
		{
			StateRefreshTimer = TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
			{
				StateRefreshTimer = null;
				RefreshStateImmediately();
			}), (Stat)null, (string)null);
		}
	}

	private void CancelStateRefresh()
	{
		if (StateRefreshTimer != null && TimerSystem.GameplayTimeInstance.Has(StateRefreshTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(StateRefreshTimer);
		}
		StateRefreshTimer = null;
	}

	private void RefreshStateImmediately(bool isForced = false)
	{
		bool isEnergyFull = PercentMachine.GetCurPercent() >= 1f;
		bool enhancedTagExist = TagComponent?.HasAnyTag((IEnumerable<int>)StateEnhancedTagIdList) ?? false;
		SetState(CalcCurState(isEnergyFull, enhancedTagExist), isForced);
	}

	private void SetState(EState state, bool isForced = false)
	{
		if (CurState == state && !isForced)
		{
			return;
		}
		EState curState = CurState;
		CurState = state;
		bool flag = (uint)(curState - 1) <= 1u;
		bool flag2 = flag;
		EState curState2 = CurState;
		flag = (uint)(curState2 - 1) <= 1u;
		bool flag3 = flag;
		if ((flag2 != flag3) | isForced)
		{
			if (flag3)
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
		bool flag4 = curState == EState.Enhanced;
		bool flag5 = CurState == EState.Enhanced;
		if (!((flag4 != flag5) | isForced))
		{
			return;
		}
		if (flag5)
		{
			StopTweenAnim(9);
			PlayTweenAnim(8);
		}
		else
		{
			StopTweenAnim(8);
			PlayTweenAnim(9);
		}
		SpecialEnergyBarSlot? barItemLight = BarItemLight;
		if (barItemLight != null)
		{
			UUIItem? keyItem = barItemLight.GetKeyItem();
			if (keyItem != null)
			{
				keyItem.SetUIActive(!flag5);
			}
		}
		SpecialEnergyBarSlot? barItemDark = BarItemDark;
		if (barItemDark != null)
		{
			UUIItem? keyItem2 = barItemDark.GetKeyItem();
			if (keyItem2 != null)
			{
				keyItem2.SetUIActive(!flag5);
			}
		}
	}

	private EState CalcCurState(bool isEnergyFull, bool enhancedTagExist)
	{
		if (enhancedTagExist)
		{
			return EState.Enhanced;
		}
		if (!isEnergyFull)
		{
			return EState.Normal;
		}
		return EState.Active;
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItemLight?.Tick(delta);
		BarItemDark?.Tick(delta);
	}
}
