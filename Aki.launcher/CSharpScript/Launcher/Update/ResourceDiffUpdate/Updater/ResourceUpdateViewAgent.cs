using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.Ui.HotFix;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Updater;

public class ResourceUpdateViewAgent : IResourceUpdateView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowNotEnoughSpaceConfirmation_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ResourceUpdateViewAgent _003C_003E4__this;

		public long totalSize;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResourceUpdateViewAgent resourceUpdateViewAgent = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0087;
				}
				resourceUpdateViewAgent.HasShowNotEnoughSpace = true;
				resourceUpdateViewAgent.NotEnoughSpace = true;
				if (resourceUpdateViewAgent.Implement != null)
				{
					val = resourceUpdateViewAgent.Implement.ShowNotEnoughSpaceConfirmation(totalSize).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowNotEnoughSpaceConfirmation_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0087;
				}
				result = true;
				goto end_IL_000e;
				IL_0087:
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

	public long ReceiveSize;

	public long CurProgress;

	public long TotalProgress;

	public long TotalSize;

	public bool NotEnoughSpace;

	public long DownloadSpeed;

	public long DownloadSpeedMax;

	public bool HasShowNotEnoughSpace;

	public string FileName = "";

	protected IResourceUpdateView? Implement;

	public long SavedSize => TotalSize + CurProgress - TotalProgress;

	[AsyncStateMachine(typeof(_003CShowNotEnoughSpaceConfirmation_003Ed__12))]
	public UniTask<bool> ShowNotEnoughSpaceConfirmation(long totalSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowNotEnoughSpaceConfirmation_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.totalSize = totalSize;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowNotEnoughSpaceConfirmation_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetImplement(IResourceUpdateView? implement)
	{
		Implement = implement;
	}

	public void UpdatePatchProgress(long receiveSize, long curProgress, long totalProgress, long downloadSpeed)
	{
		ReceiveSize = receiveSize;
		CurProgress = curProgress;
		TotalProgress = totalProgress;
		DownloadSpeed = downloadSpeed;
		if (DownloadSpeed > DownloadSpeedMax)
		{
			DownloadSpeedMax = DownloadSpeed;
		}
	}
}
