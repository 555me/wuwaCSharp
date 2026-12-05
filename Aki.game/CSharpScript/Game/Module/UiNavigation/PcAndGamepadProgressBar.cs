using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class PcAndGamepadProgressBar
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PcAndGamepadProgressBar _003C_003E4__this;

		public UUIItem pcItem;

		public UUIItem gamePadItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PcAndGamepadProgressBar pcAndGamepadProgressBar = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					pcAndGamepadProgressBar.PcProgress = new ProgressBar();
					pcAndGamepadProgressBar.GamepadProgress = new ProgressBar();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						pcAndGamepadProgressBar.PcProgress.CreateByActorAsync(((UActorComponent)pcItem).GetOwner()),
						pcAndGamepadProgressBar.GamepadProgress.CreateByActorAsync(((UActorComponent)gamePadItem).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__2>(ref val2, ref this);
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
				pcAndGamepadProgressBar.SetProgressPercent(0f);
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

	private ProgressBar PcProgress;

	private ProgressBar GamepadProgress;

	[AsyncStateMachine(typeof(_003CInit_003Ed__2))]
	public UniTask Init(UUIItem pcItem, UUIItem gamePadItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pcItem = pcItem;
		obj.gamePadItem = gamePadItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetProgressPercent(float percent)
	{
		SetPercent(percent);
		RefreshProgressVisible();
	}

	public void SetPercent(float percent)
	{
		if (Info.Instance.IsInGamepad())
		{
			GamepadProgress?.SetPercent(percent);
		}
		else
		{
			PcProgress?.SetPercent(percent);
		}
	}

	public void SetProgressVisible(bool bVisible)
	{
		if (bVisible)
		{
			RefreshProgressVisible();
			return;
		}
		PcProgress?.SetActive(visibility: false);
		GamepadProgress?.SetActive(visibility: false);
	}

	public void RefreshProgressVisible()
	{
		bool flag = Info.Instance.IsInGamepad();
		bool flag2 = !flag;
		bool flag3 = flag;
		ProgressBar pcProgress = PcProgress;
		if (pcProgress == null || pcProgress.GetActive() != flag2)
		{
			PcProgress?.SetActive(flag2);
		}
		ProgressBar gamepadProgress = GamepadProgress;
		if (gamepadProgress == null || gamepadProgress.GetActive() != flag3)
		{
			GamepadProgress?.SetActive(flag3);
		}
	}
}
