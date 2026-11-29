using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarYouNuo : SpecialEnergyBarBase
{
	private enum EChildType
	{
		SlotBarItem,
		NormalItem,
		FullItem,
		QuarterMoonItem,
		NewMoonItem,
		AniFull,
		AniQuarterMoon,
		AniNewMoon,
		AniNormal,
		NewMoonBarEffectL,
		NewMoonBarEffectR
	}

	private enum EState
	{
		Normal,
		Full,
		QuarterMoon,
		NewMoon
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarYouNuo _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarYouNuo specialEnergyBarYouNuo = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarYouNuo.BarItem = new SpecialEnergyBarYouNuoSlot();
					specialEnergyBarYouNuo.BarItem.ForceHideBottomLine = true;
					specialEnergyBarYouNuo.BarItem.ForceEffectBasePercent = 0.4390244f;
					specialEnergyBarYouNuo.BarItem.InitData(specialEnergyBarYouNuo.RoleData, specialEnergyBarYouNuo.Config);
					UniTask val = specialEnergyBarYouNuo.BarItem.InitByActorAsync(((UActorComponent)specialEnergyBarYouNuo.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__15>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarYouNuo _003C_003E4__this;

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
			SpecialEnergyBarYouNuo specialEnergyBarYouNuo = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = specialEnergyBarYouNuo.InitBarItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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

	private const float EFFECT_BASE_PERCENT = 0.4390244f;

	[StaticVariableRuleIgnore]
	private static readonly int QuarterMoonTag = GameplayTagDefine.EGameplayTagId["角色.R2T1YounuoMd10011.状态标识.环刃模式"];

	[StaticVariableRuleIgnore]
	private static readonly int NewMoonTag = GameplayTagDefine.EGameplayTagId["角色.R2T1YounuoMd10011.状态标识.月弓模式"];

	[StaticVariableRuleIgnore]
	private static readonly int NormalSkillEnableTag = GameplayTagDefine.EGameplayTagId["角色.R2T1YounuoMd10011.状态标识.E2可使用"];

	private SpecialEnergyBarYouNuoSlot? BarItem;

	private bool IsFull;

	private bool IsQuarterMoon;

	private bool IsNewMoon;

	private bool IsNormalSkillEnable;

	private EState State;

	private int CurAnim = -1;

	protected override void OnRegisterComponent()
	{
		int num = 11;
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
		span[num2] = (9, typeof(UUINiagara));
		num2++;
		span[num2] = (10, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__15))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(5);
		InitTweenAnim(6);
		InitTweenAnim(7);
		InitTweenAnim(8);
		IsQuarterMoon = TagComponent?.HasTag(QuarterMoonTag) ?? false;
		IsNewMoon = TagComponent?.HasTag(NewMoonTag) ?? false;
		IsNormalSkillEnable = TagComponent?.HasTag(NormalSkillEnableTag) ?? false;
		RefreshBarPercent(isStart: true);
		BarItem.SetKeyItemEnable(0, IsNormalSkillEnable, isStart: true);
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(QuarterMoonTag, OnQuarterMoonTagChange);
		ListenForTagAddOrRemoveChanged(NewMoonTag, OnNewMoonTagChange);
		ListenForTagAddOrRemoveChanged(NormalSkillEnableTag, OnNormalSkillEnableTagChange);
	}

	private void OnQuarterMoonTagChange(int tagId, bool tagExist)
	{
		IsQuarterMoon = tagExist;
		RefreshState();
	}

	private void OnNewMoonTagChange(int tagId, bool tagExist)
	{
		IsNewMoon = tagExist;
		RefreshState();
	}

	private void OnNormalSkillEnableTagChange(int tagId, bool tagExist)
	{
		IsNormalSkillEnable = tagExist;
		BarItem.SetKeyItemEnable(0, IsNormalSkillEnable, isStart: true);
	}

	protected override void OnBarPercentChanged()
	{
		RefreshBarPercent();
	}

	protected override void OnKeyEnableChanged()
	{
		RefreshBarPercent();
	}

	private void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		IsFull = curPercent >= 1f;
		RefreshNewMoonEffectPercent(curPercent);
		RefreshState(isStart);
	}

	private void RefreshNewMoonEffectPercent(float percent)
	{
		if (State == EState.NewMoon)
		{
			GetUiNiagara(9).SetNiagaraVarFloat("Dissolve", Math.Min(percent * 2f, 1f));
			GetUiNiagara(10).SetNiagaraVarFloat("Dissolve", Math.Max(percent * 2f - 1f, 0f));
		}
	}

	private void RefreshState(bool isStart = false)
	{
		EState eState = EState.Normal;
		if (IsQuarterMoon)
		{
			eState = EState.QuarterMoon;
		}
		else if (IsNewMoon)
		{
			eState = EState.NewMoon;
		}
		else if (IsFull)
		{
			eState = EState.Full;
		}
		if (State != eState || isStart)
		{
			State = eState;
			if (CurAnim >= 0)
			{
				StopTweenAnim(CurAnim);
				CurAnim = -1;
			}
			float fullEffectPercent = 1.1f;
			int keyItemType = 0;
			int barColor = 0;
			switch (State)
			{
			case EState.Normal:
				CurAnim = 8;
				break;
			case EState.Full:
				CurAnim = 5;
				break;
			case EState.QuarterMoon:
				keyItemType = 1;
				barColor = 1;
				CurAnim = 6;
				break;
			case EState.NewMoon:
				keyItemType = 2;
				barColor = 2;
				CurAnim = 7;
				fullEffectPercent = 0f;
				RefreshNewMoonEffectPercent(PercentMachine.GetCurPercent());
				break;
			}
			if (CurAnim >= 0)
			{
				PlayTweenAnim(CurAnim);
			}
			if (BarItem != null)
			{
				BarItem.SetKeyItemType(keyItemType);
				BarItem.SetFullEffectPercent(fullEffectPercent);
				BarItem.SetBarColor(barColor);
			}
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItem?.Tick(delta);
	}
}
