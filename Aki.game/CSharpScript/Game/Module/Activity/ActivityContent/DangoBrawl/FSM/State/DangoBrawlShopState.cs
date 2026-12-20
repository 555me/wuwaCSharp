using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityGamePlay.CommonFSMManager;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.FSM.State;

public class DangoBrawlShopState : ActivityGameplayTurnStateBase<EDangoBrawlFsmState>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlShopState _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlShopState dangoBrawlShopState = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				}
				if (!LoadingModel.Instance.IsLoading)
				{
					UniTask val2 = dangoBrawlShopState.OpenShopViewAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnterAsync_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_0096;
				}
				EventSystem.Instance.Add(EEventName.WorldDone, (Action)dangoBrawlShopState.OnWorldDone);
				dangoBrawlShopState.WorldDoneSubscribed = true;
				goto end_IL_000e;
				IL_0096:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExitAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlShopState _003C_003E4__this;

		public EDangoBrawlFsmState? next;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlShopState dangoBrawlShopState = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					dangoBrawlShopState.UnsubscribeWorldDone();
					DangoBrawlModel.Instance.GetTouchController()?.CancelInteractionIfAny();
					if (next != EDangoBrawlFsmState.TrashTalkState)
					{
						if (next != EDangoBrawlFsmState.FinalSettle)
						{
							UiManager.Instance.CloseView(EUiViewName.DangoBrawlBackpackView);
						}
						goto IL_00c6;
					}
					val = UiManager.Instance.CloseAndOpenViewAsync(EUiViewName.DangoBrawlBackpackView, EUiViewName.DangoBrawlLoadingView, null).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExitAsync_003Ed__7>(ref val, ref this);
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
				goto IL_00c6;
				IL_00c6:
				DangoBrawlModel.Instance.CleanViewData();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenShopViewAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private ActivityDangoBrawlData _003CactData_003E5__2;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ae;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0199;
				}
				_003CactData_003E5__2 = ActivityDangoBrawlController.Instance.MyActivityData;
				if (_003CactData_003E5__2 != null)
				{
					DangoBrawlModel.Instance.CreateViewData(_003CactData_003E5__2);
					val = UiManager.Instance.OpenViewAsync(EUiViewName.DangoBrawlBackpackView, _003CactData_003E5__2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenShopViewAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_00ae;
				}
				goto end_IL_0007;
				IL_0199:
				val.GetResult();
				goto end_IL_0007;
				IL_00ae:
				val.GetResult();
				if (_003CactData_003E5__2.GetShopRound() <= 1)
				{
					DangoBrawlInstBaseNotify? instBase = _003CactData_003E5__2.InstBase;
					int levelId = ((instBase != null) ? instBase.ChallengeId : 0);
					DangoBrawlInstBaseNotify? instBase2 = _003CactData_003E5__2.InstBase;
					int retryCount = ((instBase2 != null) ? instBase2.LoseCount : 0);
					val = UiManager.Instance.OpenViewAsync(EUiViewName.DangoBrawlLevelDetailView, new DangoBrawlLevelDetailViewOpenData
					{
						LevelId = levelId,
						RetryCount = retryCount,
						OnCloseCallback = () =>
						{
							UiManager.Instance.OpenView(EUiViewName.DangoBrawlShopStateTips);
						}
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenShopViewAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0199;
				}
				UiManager.Instance.OpenView(EUiViewName.DangoBrawlShopStateTips);
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CactData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CactData_003E5__2 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenShopViewThenReleaseAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlShopState _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlShopState dangoBrawlShopState = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dangoBrawlShopState.OpenShopViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenShopViewThenReleaseAsync_003Ed__4>(ref val2, ref this);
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

	private bool WorldDoneSubscribed;

	public override void Enter(EDangoBrawlFsmState? prev)
	{
	}

	[AsyncStateMachine(typeof(_003CEnterAsync_003Ed__2))]
	public override UniTask EnterAsync(EDangoBrawlFsmState? prev)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnWorldDone()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UnsubscribeWorldDone();
		LoadEntityResource();
		UniTaskExtensions.Forget(OpenShopViewThenReleaseAsync());
	}

	[AsyncStateMachine(typeof(_003COpenShopViewThenReleaseAsync_003Ed__4))]
	private UniTask OpenShopViewThenReleaseAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenShopViewThenReleaseAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenShopViewThenReleaseAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenShopViewAsync_003Ed__5))]
	private UniTask OpenShopViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenShopViewAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenShopViewAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Exit(EDangoBrawlFsmState? next)
	{
	}

	[AsyncStateMachine(typeof(_003CExitAsync_003Ed__7))]
	public override UniTask ExitAsync(EDangoBrawlFsmState? next)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExitAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.next = next;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExitAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UnsubscribeWorldDone()
	{
		if (WorldDoneSubscribed)
		{
			EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
			WorldDoneSubscribed = false;
		}
	}

	private void LoadEntityResource()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager == null)
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "[ShopState] BattleManager 为空", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			UniTaskExtensions.Forget(battleManager.LoadEntityResource());
		}
	}
}
