using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.BattleUi.Views;

public abstract class StepControllerBase : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnConfigRefresh_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public StepControllerBase _003C_003E4__this;

		public IMissionItemViewShowData showData;

		public MissionViewStepTextInfoBase config;

		private void MoveNext()
		{
			StepControllerBase stepControllerBase = _003C_003E4__this;
			try
			{
				stepControllerBase.ShowData = showData;
				stepControllerBase.Config = config;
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

	protected IMissionItemViewShowData? ShowData;

	protected MissionViewStepTextInfoBase? Config;

	public abstract bool Enable { get; }

	public virtual bool CheckTextVisible()
	{
		return true;
	}

	public virtual void OnTick(float delta)
	{
	}

	[AsyncStateMachine(typeof(_003COnConfigRefresh_003Ed__6))]
	public virtual UniTask OnConfigRefresh(IMissionItemViewShowData? showData, MissionViewStepTextInfoBase? config)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COnConfigRefresh_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.showData = showData;
		obj.config = config;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnConfigRefresh_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
