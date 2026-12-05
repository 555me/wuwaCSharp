using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.LevelLoading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Letter.View;

public class LetterBlackScreenSuppressor
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRestore_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LetterBlackScreenSuppressor _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LetterBlackScreenSuppressor letterBlackScreenSuppressor = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b6;
				}
				if (letterBlackScreenSuppressor.IsSuppressed)
				{
					letterBlackScreenSuppressor.IsSuppressed = false;
					UniTask val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, null, 0.001f, letterBlackScreenSuppressor.SavedScreenType, false, false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRestore_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_00b6;
				}
				goto end_IL_000e;
				IL_00b6:
				val.GetResult();
				end_IL_000e:;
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

	private const float FadeInDurationSec = 0.001f;

	private bool IsSuppressed;

	private EFadeInScreenShowType SavedScreenType = (EFadeInScreenShowType)1;

	public void Suppress()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (!IsSuppressed && LevelLoadingController.Instance.CheckIsOpen(ELoadingPerform.CameraFade))
		{
			IsSuppressed = true;
			SavedScreenType = (EFadeInScreenShowType)(((Nullable)BlackScreenFadeController.Instance.GetScreenColorType()) ?? 1);
			Global.CharacterCameraManager.FadeAmount = 0f;
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common);
		}
	}

	[AsyncStateMachine(typeof(_003CRestore_003Ed__4))]
	public UniTask Restore()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRestore_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRestore_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public LetterBlackScreenSuppressor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}
}
