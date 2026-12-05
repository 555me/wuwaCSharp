using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.Define;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Updater;

public class ResourceDiffUpdateUiEvent : IDiffUpdateUiEvent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowNotEnoughSpaceConfirmation_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ResourceDiffUpdateUiEvent _003C_003E4__this;

		public long totalSize;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResourceDiffUpdateUiEvent resourceDiffUpdateUiEvent = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0079;
				}
				if (resourceDiffUpdateUiEvent.UiAgent != null)
				{
					val = resourceDiffUpdateUiEvent.UiAgent.ShowNotEnoughSpaceConfirmation(totalSize).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowNotEnoughSpaceConfirmation_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_0079;
				}
				result = true;
				goto end_IL_000e;
				IL_0079:
				result = val.GetResult();
				end_IL_000e:;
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

	private ResourceUpdateViewAgent? UiAgent;

	public Action<long, string?>? TryShowNoticeWindowOnce { get; set; }

	public bool? ShouldShowNoticeWindow { get; set; }

	public bool IsCompatible()
	{
		return true;
	}

	[AsyncStateMachine(typeof(_003CShowNotEnoughSpaceConfirmation_003Ed__6))]
	public UniTask<bool> ShowNotEnoughSpaceConfirmation(long totalSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowNotEnoughSpaceConfirmation_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.totalSize = totalSize;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowNotEnoughSpaceConfirmation_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdatePatchProgress(long receiveSize, long curProgress, long totalProgress, long downloadSpeed)
	{
		UiAgent?.UpdatePatchProgress(receiveSize, curProgress, totalProgress, downloadSpeed);
	}

	public void InitEvent(ResourceUpdateViewAgent uiAgent)
	{
		UiAgent = uiAgent;
	}

	public UniTask WaitFrame(int? num = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public UniTask ShowInfo(bool bWithProgress, string? textId, bool bUseTag = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public UniTask UpdateProgress(bool bNeedWait, float rate, string textId, params string[] args)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public UniTask UpdatePatchDownProgress(bool bNeedWait, float rate, string fileName, string speedText, string sizeCurrent, string sizeTotal)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (UiAgent != null)
		{
			UiAgent.FileName = fileName;
		}
		return UniTask.CompletedTask;
	}

	public virtual UniTask<bool> ShowDialog(bool bSelect, string titleId, string contentId, string? leftId, string? rightId, string? middleId, params string[] contentArgs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.FromResult<bool>(true);
	}
}
