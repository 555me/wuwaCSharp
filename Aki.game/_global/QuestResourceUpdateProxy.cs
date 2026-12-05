using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class QuestResourceUpdateProxy : IResourceUpdateView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowNotEnoughSpaceConfirmation_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public long totalSize;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTaskCompletionSource<bool> tcs;
				Awaiter<bool> val;
				if (num != 0)
				{
					DownloadVideoResNotEnoughSpaceLogData downloadVideoResNotEnoughSpaceLogData = new DownloadVideoResNotEnoughSpaceLogData
					{
						i_popup_type = 2,
						b_if_storage_alert = true,
						i_required_space = (int)(totalSize / 1048576)
					};
					long freeSpace = VideoResUpdate.Instance.GetFreeSpace();
					downloadVideoResNotEnoughSpaceLogData.i_remaining_space = (int)(freeSpace / 1048576);
					LogReportController.Instance.LogReport(downloadVideoResNotEnoughSpaceLogData);
					QuestResourceModel.Instance.SetIsReportDownloadNotEnoughSpace(result: true);
					QuestResourceModel.Instance.SetIsDownloadNotEnoughSpaceError(result: true);
					tcs = new UniTaskCompletionSource<bool>();
					ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.VideoResDownLoadShortOfSpaceConfirm);
					string text = LauncherTextLib.SpaceSizeFormat(totalSize);
					confirmBoxDataNew.SetTextArgs(text);
					confirmBoxDataNew.FunctionMap.Add(2, ConfirmCallback);
					confirmBoxDataNew.FunctionMap.Add(1, CancelCallback);
					confirmBoxDataNew.FunctionMap.Add(0, CancelCallback);
					ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowNotEnoughSpaceConfirmation_003Ed__0>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
				void CancelCallback()
				{
					tcs.TrySetResult(false);
					AppUtil.QuitGame("DownloadVideo");
				}
				void ConfirmCallback()
				{
					tcs.TrySetResult(true);
				}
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

	[AsyncStateMachine(typeof(_003CShowNotEnoughSpaceConfirmation_003Ed__0))]
	public UniTask<bool> ShowNotEnoughSpaceConfirmation(long totalSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowNotEnoughSpaceConfirmation_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.totalSize = totalSize;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowNotEnoughSpaceConfirmation_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdatePatchProgress(long receiveSize, long curProgress, long totalProgress, long downloadSpeed)
	{
	}
}
