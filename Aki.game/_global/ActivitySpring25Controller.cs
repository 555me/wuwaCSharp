using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Spring25;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class ActivitySpring25Controller : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHandleInviteClickInMainView_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySpring25Controller _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySpring25Controller activitySpring25Controller = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cf;
				}
				if (Spring25Model.Instance.IsAllInvited)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("Springsystem_6");
					EventSystem.Instance.Emit(EEventName.Spring25UnlockAnimDone);
				}
				else
				{
					if (Spring25Model.Instance.IsInviteAvailableExternal)
					{
						val = activitySpring25Controller.RequestSpringSignDrawRoleRequest().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CHandleInviteClickInMainView_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_00cf;
					}
					ScrollingTipsController.Instance.ShowTipsByTextId("SpringMessage_2");
					EventSystem.Instance.Emit(EEventName.Spring25UnlockAnimDone);
				}
				goto end_IL_000e;
				IL_00cf:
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
	private struct _003CHandleTryOpenShareViewAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySpring25Controller _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected Obj, but got Unknown
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySpring25Controller activitySpring25Controller = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0099;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fd;
				}
				UniTask val2;
				if (Spring25Model.Instance.IsAllInvited && activitySpring25Controller.WaitForRewardClosePromise == null)
				{
					activitySpring25Controller.WaitForRewardClosePromise = new CustomPromise();
					val2 = activitySpring25Controller.RequestSpringSignPhotoRewardRequest();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleTryOpenShareViewAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_0099;
				}
				goto end_IL_000e;
				IL_0099:
				val.GetResult();
				val2 = activitySpring25Controller.WaitForRewardClosePromise.Promise;
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleTryOpenShareViewAsync_003Ed__24>(ref val, ref this);
					return;
				}
				goto IL_00fd;
				IL_00fd:
				val.GetResult();
				activitySpring25Controller.WaitForRewardClosePromise = null;
				PhotoSaveViewParam param = new PhotoSaveViewParam
				{
					ScreenShot = false,
					PrepareFullScreenShot = false,
					IsHiddenBattleView = false,
					Spring25Data = new Spring25ShareData
					{
						PhotoPath = Spring25Model.Instance.SharePhotoPath
					},
					RoleSkinData = null,
					HandBookPhotoData = null,
					GachaData = null,
					FragmentMemory = null,
					ShareId = 1
				};
				UiManager.Instance.OpenView(EUiViewName.PhotoSaveView, param);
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
	private struct _003CRequestSpringSignDrawRewardRequest_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int id;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					SpringSignDrawRewardRequest val = SpringSignDrawRewardRequest.Create();
					val.Id = id;
					val2 = Net.Instance.CallAsync((ERequestMessageId)16346, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestSpringSignDrawRewardRequest_003Ed__9>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SpringSignDrawRewardResponse val3 = (SpringSignDrawRewardResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 22393);
					}
					else
					{
						Spring25Model.Instance.SyncSpringSignDrawRewardResponse(id);
						EventSystem.Instance.Emit(EEventName.Spring25DrawRewardDone);
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Spring25Model.Instance.CurrentActivityId);
					}
				}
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
	private struct _003CRequestSpringSignDrawRoleRequest_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					SpringSignDrawRoleRequest val = SpringSignDrawRoleRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)16367, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestSpringSignDrawRoleRequest_003Ed__8>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SpringSignDrawRoleResponse val3 = (SpringSignDrawRoleResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 15891);
					result = false;
				}
				else
				{
					Spring25Model.Instance.SyncSpringSignDrawRoleResponse(val3);
					EventSystem.Instance.Emit(EEventName.Spring25InviteDone);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Spring25Model.Instance.CurrentActivityId);
					result = true;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestSpringSignPhotoRewardRequest_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					SpringSignPhotoRewardRequest val = SpringSignPhotoRewardRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)26431, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestSpringSignPhotoRewardRequest_003Ed__11>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SpringSignPhotoRewardResponse val3 = (SpringSignPhotoRewardResponse)val2.GetResult();
				if (val3 != null && (int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 26741);
				}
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
	private struct _003CRequestSpringSignSkinRewardRequest_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					SpringSignSkinRewardRequest val = SpringSignSkinRewardRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)15696, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestSpringSignSkinRewardRequest_003Ed__10>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SpringSignSkinRewardResponse val3 = (SpringSignSkinRewardResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 23032);
					}
					else
					{
						Spring25Model.Instance.SyncSpringSignSkinRewardResponse();
						EventSystem.Instance.Emit(EEventName.Spring25SkinRewardDone);
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Spring25Model.Instance.CurrentActivityId);
					}
				}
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

	private CustomPromise? WaitForRewardClosePromise;

	private static ActivitySpring25Controller? _Instance;

	public static ActivitySpring25Controller Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_SpringAGuide";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySpring25SubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return Spring25Model.Instance.ActivityData;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.Spring25MainView) && !UiManager.Instance.IsViewOpen(EUiViewName.Spring25InfoView) && !UiManager.Instance.IsViewOpen(EUiViewName.Spring25DialogueView) && !UiManager.Instance.IsViewOpen(EUiViewName.Spring25EnvelopeView))
		{
			return UiManager.Instance.IsViewOpen(EUiViewName.Spring25LetterListView);
		}
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnCloseRewardView, (Action)HandleOnCloseRewardView);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnCloseRewardView, (Action)HandleOnCloseRewardView);
	}

	[AsyncStateMachine(typeof(_003CRequestSpringSignDrawRoleRequest_003Ed__8))]
	public UniTask<bool> RequestSpringSignDrawRoleRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestSpringSignDrawRoleRequest_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestSpringSignDrawRoleRequest_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestSpringSignDrawRewardRequest_003Ed__9))]
	public UniTask RequestSpringSignDrawRewardRequest(int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestSpringSignDrawRewardRequest_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.id = id;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestSpringSignDrawRewardRequest_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestSpringSignSkinRewardRequest_003Ed__10))]
	private UniTask RequestSpringSignSkinRewardRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestSpringSignSkinRewardRequest_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestSpringSignSkinRewardRequest_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestSpringSignPhotoRewardRequest_003Ed__11))]
	private UniTask RequestSpringSignPhotoRewardRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestSpringSignPhotoRewardRequest_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestSpringSignPhotoRewardRequest_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void HandleConfirmClickInActivitySubView()
	{
		UiManager.Instance.OpenView(EUiViewName.Spring25MainView, Spring25Model.Instance.BuildMainViewData());
	}

	[AsyncStateMachine(typeof(_003CHandleInviteClickInMainView_003Ed__13))]
	public UniTask HandleInviteClickInMainView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleInviteClickInMainView_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleInviteClickInMainView_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void HandleGiftClickInMainView()
	{
		UiManager.Instance.OpenView(EUiViewName.Spring25InfoView, Spring25Model.Instance.BuildInfoViewData());
	}

	public void HandleLetterClickInMainView()
	{
		if (Spring25Model.Instance.IsLetterListViewAvailable)
		{
			Spring25Model.Instance.InitLetterSignIdForLetterListView();
			UiManager.Instance.OpenView(EUiViewName.Spring25LetterListView, Spring25Model.Instance.BuildLetterListViewData());
		}
		else
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SpringMessage_1");
		}
	}

	public void HandleResetCurrentSignId()
	{
		Spring25Model.Instance.ResetCurrentSignId();
	}

	public void HandleOpenOpeningDialogViewInMainView()
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.Spring25FirstEnter, value: false);
		Spring25DialogueViewData param = Spring25Model.Instance.BuildStartDialogueViewData();
		UiManager.Instance.OpenView(EUiViewName.Spring25DialogueView, param);
	}

	public void HandleLetterClickInLetterListView(int signId)
	{
		Spring25Model.Instance.TrySetCurrentLetterSignId(signId);
	}

	public void HandleHelpClick()
	{
		int helpId = Spring25Model.Instance.HelpId;
		HelpController.Instance.OpenHelpById(helpId);
	}

	public void HandleConfirmClickInDialogueView()
	{
		UiManager.Instance.CloseView(EUiViewName.Spring25DialogueView);
		if (Spring25Model.Instance.NeedOpenEnvelopeView)
		{
			UiManager.Instance.OpenView(EUiViewName.Spring25EnvelopeView, Spring25Model.Instance.BuildEnvelopeViewData());
		}
	}

	public void HandleOpenSkinPreview()
	{
		RoleSkinData roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(81011102);
		if (roleSkinData != null)
		{
			SkinController instance = SkinController.Instance;
			int num = 1;
			List<RoleSkinData> list = new List<RoleSkinData>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<RoleSkinData> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = roleSkinData;
			instance.OpenBuyRoleSkinPreviewDetailViewByRoleSkinData(list);
		}
	}

	public void HandleRequestRewardSkin()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (!Spring25Model.Instance.IsSkinRewarded)
		{
			RequestSpringSignSkinRewardRequest();
		}
	}

	public void HandleWhenUnlockAnimEnd()
	{
		Spring25DialogueViewData spring25DialogueViewData = Spring25Model.Instance.BuildDialogueViewData();
		if (spring25DialogueViewData != null)
		{
			UiManager.Instance.OpenView(EUiViewName.Spring25DialogueView, spring25DialogueViewData);
		}
	}

	[AsyncStateMachine(typeof(_003CHandleTryOpenShareViewAsync_003Ed__24))]
	public UniTask HandleTryOpenShareViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleTryOpenShareViewAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleTryOpenShareViewAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HandleOnCloseRewardView()
	{
		CustomPromise? waitForRewardClosePromise = WaitForRewardClosePromise;
		if (waitForRewardClosePromise != null)
		{
			waitForRewardClosePromise.SetResult();
		}
	}

	public static ActivitySpring25Controller GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ActivitySpring25Controller();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivitySpring25Controller()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
