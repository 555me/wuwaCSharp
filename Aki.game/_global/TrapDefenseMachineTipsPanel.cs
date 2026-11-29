using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TrapDefenseMachineTipsPanel : BattleChildViewPanel
{
	private static class EComponentDefine
	{
		public const int Name = 0;

		public const int Desc = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMachineTipsPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMachineTipsPanel trapDefenseMachineTipsPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = trapDefenseMachineTipsPanel.Sequence.PlaySequenceAsync("Close", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__8>(ref val2, ref this);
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

	protected UiSequencePlayer Sequence;

	protected TrapDefenseBuildingDevelopItemData? Data;

	protected bool IsMobileRouletteVisible;

	private bool IsCanShow
	{
		get
		{
			if (!IsMobileRouletteVisible)
			{
				return Data?.IsBuilding ?? false;
			}
			return false;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	public override void InitializeTemp()
	{
		Sequence = new UiSequencePlayer(GetRootItem());
	}

	protected override void OnBeforeDestroy()
	{
		Sequence.Clear();
	}

	protected override void OnBeforeShow()
	{
		Sequence.PlaySequencePurely("Start");
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__8))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override bool OnCheckBattleChildViewPanelShowCondition()
	{
		return IsCanShow;
	}

	private void RefreshMachineTips()
	{
		if (IsCanShow)
		{
			ShowBattleChildViewPanel();
		}
		else
		{
			HideBattleChildViewPanel();
		}
	}

	public void SetMachineItem(TrapDefenseBuildingDevelopItemData? data)
	{
		if (data == Data)
		{
			return;
		}
		if (data != null && data.IsBuilding)
		{
			var (textStringId, args) = data.GetDesc();
			LguiUtil.Instance.SetLocalTextNew(GetText(0), data.GetName());
			LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId, args);
			TrapDefenseBuildingDevelopItemData? data2 = Data;
			if (data2 != null && data2.IsBuilding)
			{
				Sequence.PlaySequencePurely("Switch");
			}
		}
		Data = data;
		RefreshMachineTips();
	}

	public void RefreshMachineStateByRoulette(bool isVisible)
	{
		IsMobileRouletteVisible = isVisible;
		RefreshMachineTips();
	}
}
