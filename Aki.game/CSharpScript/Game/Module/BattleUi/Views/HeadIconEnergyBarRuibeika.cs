using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class HeadIconEnergyBarRuibeika : HeadIconEnergyBarBase
{
	private enum EState
	{
		StateGun,
		StateRifle,
		StateUlt
	}

	private class EChildType
	{
		public const int PnlBarC1 = 0;

		public const int PnlItemC1 = 1;

		public const int FullCtrl = 2;

		public const int AniRed = 3;

		public const int AniGreen = 4;

		public const int AniR2G = 5;

		public const int AniG2R = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HeadIconEnergyBarRuibeika _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HeadIconEnergyBarRuibeika headIconEnergyBarRuibeika = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					headIconEnergyBarRuibeika.InitDotItems(headIconEnergyBarRuibeika.C1DotItems, 1, 0);
					UniTask val = ((UiPanelBase)headIconEnergyBarRuibeika).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private EState CurState;

	private bool IsFull;

	private readonly List<SpecialEnergyBarRuibeikaDot> C1DotItems = new List<SpecialEnergyBarRuibeikaDot>();

	protected override void OnRegisterComponent()
	{
		int num = 7;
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
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitDotItems(List<SpecialEnergyBarRuibeikaDot> arr, int org, int parent)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(org);
		UUIItem item2 = GetItem(parent);
		HeadIconEnergyBar value = Config.Value;
		int num = value.Params(0);
		int num2 = ((num != 0) ? num : 9);
		for (int i = 0; i < num2; i++)
		{
			AActor actor = (AActor)((i == 0) ? ((object)((UActorComponent)item).GetOwner()) : ((object)LguiUtil.Instance.DuplicateActor(((UActorComponent)item).GetOwner(), (USceneComponent?)(object)item2)));
			SpecialEnergyBarRuibeikaDot specialEnergyBarRuibeikaDot = new SpecialEnergyBarRuibeikaDot();
			specialEnergyBarRuibeikaDot.SkipDestroyActor = true;
			specialEnergyBarRuibeikaDot.Index = i;
			specialEnergyBarRuibeikaDot.CreateByActorAsync(actor);
			arr.Add(specialEnergyBarRuibeikaDot);
		}
	}

	protected override void OnStart()
	{
		base.OnStart();
		for (int i = 3; i <= 6; i++)
		{
			InitTweenAnim(i);
		}
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.状态.手枪状态"], onStateChanged(EState.StateGun));
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.状态.铁胆状态"], onStateChanged(EState.StateRifle));
		SetState(GetCurrentStateByTag(), force: true);
		BaseTagComponent.TTagSwitchedCallback onStateChanged(EState state)
		{
			return (int tagId, bool tagExist) =>
			{
				if (tagExist)
				{
					SetState(state);
				}
			};
		}
	}

	protected override void OnBeforeShow()
	{
		CurState = GetCurrentStateByTag();
		base.OnBeforeShow();
		RefreshBarPercent(bForce: true, forceColor: true);
	}

	private EState GetCurrentStateByTag()
	{
		if (TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.状态.铁胆状态"]) != true)
		{
			return EState.StateGun;
		}
		return EState.StateRifle;
	}

	private int GetCurrentColorAnim()
	{
		if (CurState != EState.StateGun)
		{
			return 3;
		}
		return 4;
	}

	private void PlayCurrentColorAnim()
	{
		int currentColorAnim = GetCurrentColorAnim();
		StopTweenAnim((currentColorAnim == 4) ? 3 : 4);
		PlayTweenAnim(currentColorAnim);
	}

	private void SetState(EState state, bool force = false)
	{
		if (CurState != state || force)
		{
			CurState = state;
			RefreshBarPercent(bForce: true, forceColor: true);
		}
	}

	protected override void OnBarPercentChanged()
	{
		RefreshBarPercent();
	}

	private void RefreshBarPercent(bool bForce = false, bool forceColor = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool flag = curPercent >= 1f;
		List<SpecialEnergyBarRuibeikaDot> c1DotItems = C1DotItems;
		float num = 0.5f / (float)c1DotItems.Count;
		double num2 = (flag ? ((double)c1DotItems.Count) : Math.Floor(curPercent * (float)c1DotItems.Count));
		for (int i = 0; i < c1DotItems.Count; i++)
		{
			bool b = ((i == 0) ? (curPercent > num) : ((double)i < num2));
			c1DotItems[i].SetVisible(b, CurState == EState.StateGun, bForce);
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (forceColor || (flag && !IsFull))
		{
			PlayCurrentColorAnim();
		}
		IsFull = flag;
	}
}
