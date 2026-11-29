using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TrapDefenseMissionPanel : BattleChildViewPanel
{
	private static class EComponentDefine
	{
		public const int MissionItem = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMissionPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMissionPanel trapDefenseMissionPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					trapDefenseMissionPanel.MissionPanel = new MissionPanel();
					trapDefenseMissionPanel.MissionPanel.OpenParam = EBattleUiChild.Mission;
					UniTask val = trapDefenseMissionPanel.MissionPanel.CreateThenShowByResourceIdAsync("UiItem_Mission", trapDefenseMissionPanel.GetItem(0));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__3>(ref val2, ref this);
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

	protected MissionPanel MissionPanel;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIItem)) };
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__3))]
	public override UniTask InitializeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnShowBattleChildViewPanel(bool isFirst)
	{
		MissionPanel.ShowBattleChildViewPanel();
	}

	protected override void OnHideBattleChildViewPanel()
	{
		MissionPanel.HideBattleChildViewPanel();
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		MissionPanel.OnTickBattleChildViewPanel(delta);
	}

	public override void Reset()
	{
		MissionPanel.Reset();
	}
}
