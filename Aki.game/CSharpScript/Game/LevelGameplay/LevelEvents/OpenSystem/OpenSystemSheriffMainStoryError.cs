using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Sheriff;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.OpenSystem;

public class OpenSystemSheriffMainStoryError : OpenSystemBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteOpenView_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public OpenSystemSheriffMainStoryError _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<int?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OpenSystemSheriffMainStoryError openSystemSheriffMainStoryError = _003C_003E4__this;
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				Awaiter val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0137;
					}
					openSystemSheriffMainStoryError.OpenMapPromise = new CustomPromise();
					SheriffController.Instance.OpenSheriffMap(new SheriffMapPanelParam
					{
						IsError = true
					});
					EventSystem.Instance.Once<EWorldMapExtraUiPanelName>(EEventName.OnWorldMapExtraUiOpen, openSystemSheriffMainStoryError.OnWorldMapExtraUiOpen);
					UniTask promise = openSystemSheriffMainStoryError.OpenMapPromise.Promise;
					val2 = promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteOpenView_003Ed__2>(ref val2, ref this);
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
				openSystemSheriffMainStoryError.OpenMapPromise = null;
				val = UiManager.Instance.OpenViewAsync(EUiViewName.SheriffErrorView).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CExecuteOpenView_003Ed__2>(ref val, ref this);
					return;
				}
				goto IL_0137;
				IL_0137:
				hasValue = val.GetResult().HasValue;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(hasValue);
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

	private CustomPromise? OpenMapPromise;

	public OpenSystemSheriffMainStoryError(LevelEventOpenSystem eventBase)
		: base(eventBase)
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteOpenView_003Ed__2))]
	public override UniTask<bool> ExecuteOpenView(OpenSystemBoard inParams, GeneralContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteOpenView_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteOpenView_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnWorldMapExtraUiOpen(EWorldMapExtraUiPanelName panelName)
	{
		if (panelName == EWorldMapExtraUiPanelName.SheriffMapPanel)
		{
			CustomPromise? openMapPromise = OpenMapPromise;
			if (openMapPromise != null)
			{
				openMapPromise.SetResult();
			}
		}
	}

	public override EUiViewName? GetViewName(OpenSystemBoard? inParams = null, GeneralContext? context = null)
	{
		return EUiViewName.SheriffErrorView;
	}
}
