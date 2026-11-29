using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Launcher.DiffPatch.Procedure;

public class IosDiffPatchProcedure : MobileDiffPatchProcedure
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPromptDownload_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public long updateSize;

		public IosDiffPatchProcedure _003C_003E4__this;

		public DiffUpdate update;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IosDiffPatchProcedure iosDiffPatchProcedure = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_012e;
					}
					if (!BaseConfigController.Instance.GetIosAuditFirstDownloadTip() || updateSize <= 0 || iosDiffPatchProcedure.ViewMgr == null)
					{
						goto IL_00cd;
					}
					val = iosDiffPatchProcedure.ViewMgr.ShowDialog(false, "DownloadTitle", "FirstDownloadTip", null, null, "ConfirmText", LauncherTextLib.SpaceSizeFormat(updateSize)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPromptDownload_003Ed__1>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto IL_00cd;
				IL_012e:
				result = val.GetResult();
				goto end_IL_000e;
				IL_00cd:
				val = ((MobileDiffPatchProcedure)iosDiffPatchProcedure).PromptDownload(updateSize, update).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPromptDownload_003Ed__1>(ref val, ref this);
					return;
				}
				goto IL_012e;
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

	public IosDiffPatchProcedure(AppPathMisc pathMisc, HotFixManager viewMgr)
		: base(pathMisc, viewMgr)
	{
	}

	[AsyncStateMachine(typeof(_003CPromptDownload_003Ed__1))]
	protected override UniTask<bool> PromptDownload(long updateSize, DiffUpdate update)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPromptDownload_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.updateSize = updateSize;
		obj.update = update;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPromptDownload_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
