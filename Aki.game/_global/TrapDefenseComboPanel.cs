using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TrapDefenseComboPanel : BattleChildViewPanel
{
	private static class EComponentDefine
	{
		public const int ComboNum = 0;

		public const int AdvancedPerformance = 1;

		public const int ComboItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseComboPanel _003C_003E4__this;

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
			TrapDefenseComboPanel trapDefenseComboPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = trapDefenseComboPanel.Sequence.PlaySequenceAsync("Close", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__9>(ref val2, ref this);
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

	protected float DurationTime;

	protected float RemainTime;

	protected float AdvancedPerformanceThreshold;

	protected UiSequencePlayer Sequence;

	protected UiSequencePlayer ComboNumSequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIArtText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		Sequence = new UiSequencePlayer(GetRootItem());
		ComboNumSequence = new UiSequencePlayer(GetItem(2));
		DurationTime = TrapDefenseConfig.Instance.GetTrapDefenseComboDuration();
		AdvancedPerformanceThreshold = TrapDefenseConfig.Instance.GetTrapDefenseComboAdvancedPerformanceThreshold();
	}

	protected override void OnBeforeShow()
	{
		Sequence.PlaySequencePurely("Start");
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__9))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		Sequence.Clear();
		ComboNumSequence.Clear();
	}

	protected override bool OnCheckBattleChildViewPanelShowCondition()
	{
		return RemainTime > 0f;
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		if (!(RemainTime <= 0f))
		{
			RemainTime -= delta;
			if (RemainTime <= 0f)
			{
				HideBattleChildViewPanel();
			}
		}
	}

	public void RefreshComboNum(int comboNum)
	{
		GetArtText(0).SetText(comboNum.ToString());
		ComboNumSequence.PlaySequencePurely("Up");
		GetItem(1).SetUIActive((float)comboNum >= AdvancedPerformanceThreshold);
		RemainTime = DurationTime * (float)TimeUtil.Instance.InverseMillisecond;
		ShowBattleChildViewPanel();
	}

	public void HideComboPanel()
	{
		if (RemainTime > 0f)
		{
			RemainTime = 0f;
			HideBattleChildViewPanel();
		}
	}
}
