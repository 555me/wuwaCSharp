using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Module.PhoneMessage.View;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

[Controller(0)]
public class PhoneMsgController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetOneMessageAsReadAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int shortMessageId;

		private PhoneMsgShortMsgData _003Cdata_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Expected Obj, but got Unknown
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00be;
				}
				_003Cdata_003E5__2 = PhoneMsgModel.Instance.GetPhoneMsgShortMsgDataByShortMsgId(shortMessageId);
				if (_003Cdata_003E5__2 == null)
				{
					result = false;
				}
				else
				{
					if (!_003Cdata_003E5__2.IsRead)
					{
						ShortMessageReadRequest val2 = ShortMessageReadRequest.Create();
						val2.ConfigId = shortMessageId;
						val = Net.Instance.CallAsync((ERequestMessageId)22565, (IMessage)(object)val2, 0).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSetOneMessageAsReadAsync_003Ed__19>(ref val, ref this);
							return;
						}
						goto IL_00be;
					}
					result = true;
				}
				goto end_IL_0007;
				IL_00be:
				ShortMessageReadResponse val3 = (ShortMessageReadResponse)val.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrCode == 0)
				{
					_003Cdata_003E5__2.IsRead = true;
					EventSystem.Instance.Emit(EEventName.OnPhoneMsgSetAsRead, shortMessageId);
					result = true;
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrCode, 22561);
					result = false;
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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
	private struct _003CShortMessageReceiveAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int shortMessageId;

		private PhoneMsgShortMsgData _003Cdata_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Expected Obj, but got Unknown
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				}
				_003Cdata_003E5__2 = PhoneMsgModel.Instance.GetPhoneMsgShortMsgDataByShortMsgId(shortMessageId);
				if (_003Cdata_003E5__2 != null)
				{
					ShortMessageReceivedRequest val2 = ShortMessageReceivedRequest.Create();
					val2.ConfigId = shortMessageId;
					val = Net.Instance.CallAsync((ERequestMessageId)25967, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CShortMessageReceiveAsync_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_00aa;
				}
				result = false;
				goto end_IL_0007;
				IL_00aa:
				ShortMessageReceivedResponse val3 = (ShortMessageReceivedResponse)val.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrCode == 0)
				{
					_003Cdata_003E5__2.IsReceived = true;
					EventSystem.Instance.Emit(EEventName.OnPhoneMsgSetReceived, shortMessageId);
					result = true;
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrCode, 15611);
					result = false;
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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
	private struct _003CShortMessageReplyAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int shortMessageId;

		public int talkIndex;

		public int selectId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected Obj, but got Unknown
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ShortMessageReplyRequest val = ShortMessageReplyRequest.Create();
					val.ConfigId = shortMessageId;
					val.CurOptionId = talkIndex;
					val.SelectId = selectId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)19917, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CShortMessageReplyAsync_003Ed__20>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ShortMessageReplyResponse val3 = (ShortMessageReplyResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrCode == 0)
				{
					PhoneMsgModel.Instance.SetShortMsgOptionData(shortMessageId, talkIndex, selectId);
					result = true;
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrCode, 15611);
					result = false;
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
	private struct _003CUpdateProgressOfOneMessageAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int readIndex;

		public int shortMessageId;

		public bool isFinish;

		private int _003Cprogress_003E5__2;

		private PhoneMsgShortMsgData _003Cdata_003E5__3;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Expected Obj, but got Unknown
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d8;
				}
				_003Cprogress_003E5__2 = PhoneMsgModel.Instance.CoverReadIndexToServerProgress(readIndex);
				_003Cdata_003E5__3 = PhoneMsgModel.Instance.GetPhoneMsgShortMsgDataByShortMsgId(shortMessageId);
				if (_003Cdata_003E5__3 != null)
				{
					ShortMessageUpdateRequest val2 = ShortMessageUpdateRequest.Create();
					val2.ConfigId = shortMessageId;
					val2.LastConfigId = _003Cprogress_003E5__2;
					val2.IsFinish = isFinish;
					val = Net.Instance.CallAsync((ERequestMessageId)27550, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CUpdateProgressOfOneMessageAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_00d8;
				}
				result = false;
				goto end_IL_0007;
				IL_00d8:
				ShortMessageUpdateResponse val3 = (ShortMessageUpdateResponse)val.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrCode == 0)
				{
					_003Cdata_003E5__3.LatestProgress = _003Cprogress_003E5__2;
					EventSystem.Instance.Emit(EEventName.OnPhoneMsgReadProgressUpdate, shortMessageId, _003Cprogress_003E5__2, isFinish);
					result = true;
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrCode, 16431);
					result = false;
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__3 = null;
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

	public bool IsPhoneMsgTipEnable = true;

	private static PhoneMsgController? _Instance;

	public static PhoneMsgController Instance => _Instance;

	protected override bool OnInit()
	{
		OnAddEvents();
		OnRegisterNetEvent();
		InputManager.Instance.RegisterOpenViewFunc(EUiViewName.PhoneMsgPanelViewBig, OpenPhoneMsgPanelViewBigByShortKey);
		return true;
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		OnUnRegisterNetEvent();
		return true;
	}

	protected void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.ShowFloatTips, (Action)TryShowPhoneMsgTipView);
		EventSystem.Instance.Add(EEventName.OnNewPhoneMsgNeedShowTips, (Action)TryShowPhoneMsgTipView);
	}

	protected void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.ShowFloatTips, (Action)TryShowPhoneMsgTipView);
		EventSystem.Instance.Remove(EEventName.OnNewPhoneMsgNeedShowTips, (Action)TryShowPhoneMsgTipView);
	}

	protected void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)19319, (Action<IMessage, CallbackStatus>)OnPhoneMsgNotify);
		Net.Instance.Register((ENotifyMessageId)16878, (Action<IMessage, CallbackStatus>)OnPhoneMsgDialogAndBgAddNotify);
	}

	protected void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)19319);
		Net.Instance.UnRegister((ENotifyMessageId)16878);
	}

	public void OpenPhoneMsgPanelViewBigByShortKey()
	{
		if (FunctionModel.Instance.IsOpen(10130))
		{
			if (!UiManager.Instance.IsViewOpen(EUiViewName.PhoneMsgPanelViewBig))
			{
				OpenAndJumpShowTipShortMessage(EPhoneMsgOpenWay.HotKey, EPhoneMsgViewType.Big);
			}
			else
			{
				UiManager.Instance.CloseView(EUiViewName.PhoneMsgPanelViewBig);
			}
		}
	}

	public void OpenAndJumpShowTipShortMessage(EPhoneMsgOpenWay openWay, EPhoneMsgViewType viewType)
	{
		int currentShowingMsgIdInSmallHead = PhoneMsgModel.Instance.CurrentShowingMsgIdInSmallHead;
		PhoneMsgPanelViewData param = new PhoneMsgPanelViewData
		{
			ShortMessage = null,
			NeedShowTips = false,
			OpenWay = openWay,
			ViewType = viewType
		};
		if (currentShowingMsgIdInSmallHead != 0)
		{
			Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(currentShowingMsgIdInSmallHead);
			param = new PhoneMsgPanelViewData
			{
				ShortMessage = phoneMsgConfig,
				NeedShowTips = false,
				OpenWay = openWay,
				ViewType = viewType
			};
		}
		UiManager.Instance.OpenView(EUiViewName.PhoneMsgPanelViewBig, param);
	}

	public void QuickOpenPhoneMsgPanelViewBig(int msgId, EPhoneMsgOpenWay openWay)
	{
		Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(msgId);
		if (!phoneMsgConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)319, (ELogAuthor)44, "短信配置不存在，msgId: " + msgId, default(ReadOnlySpan<(string, object)>));
			return;
		}
		PhoneMsgPanelViewData param = new PhoneMsgPanelViewData
		{
			ShortMessage = phoneMsgConfig,
			NeedShowTips = false,
			OpenWay = openWay,
			ViewType = EPhoneMsgViewType.Big
		};
		UiManager.Instance.OpenView(EUiViewName.PhoneMsgPanelViewBig, param);
	}

	private void OnPhoneMsgNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ShortMessageUpdateNotify val = (ShortMessageUpdateNotify)msg;
		if (val != null)
		{
			PhoneMsgModel.Instance.OnPhoneMsgUpdateNotify(val);
		}
	}

	private void TryShowPhoneMsgTipView()
	{
		if (UiModel.Instance.IsInMainView && IsPhoneMsgTipEnable && PhoneMsgModel.Instance.CheckIsInWhiteList())
		{
			TopPanelCheckAndPlayPhoneSequence();
			OpenPhoneMsgTipView();
		}
	}

	public void OpenPhoneMsgTipView()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		List<int> currentToBeNotifiedMsgArray = PhoneMsgModel.Instance.CurrentToBeNotifiedMsgArray;
		if (!PhoneMsgModel.Instance.IsPhoneChatShowInitDone)
		{
			Log.Instance.Warn((ELogModule)319, (ELogAuthor)44, "[仅警告，无需处理] 聊天气泡&背景未初始化完成，不能弹出短信弹窗提示，已缓存等待初始化完成后会正常弹出", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int count = currentToBeNotifiedMsgArray.Count;
		for (int i = 0; i < count; i++)
		{
			int shortMessageId = currentToBeNotifiedMsgArray[i];
			Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(shortMessageId);
			if (phoneMsgConfig.HasValue)
			{
				ShortMessage value = phoneMsgConfig.Value;
				switch ((ETipsType)value.TipType)
				{
				case ETipsType.TipsB:
					Log.Instance.Error((ELogModule)319, (ELogAuthor)44, "短信弹窗提示类型B未已经弃用,请通知策划更改配置", default(ReadOnlySpan<(string, object)>));
					break;
				case ETipsType.TipsC:
				{
					PhoneMsgPanelViewData param3 = new PhoneMsgPanelViewData
					{
						ShortMessage = phoneMsgConfig,
						NeedShowTips = true,
						OpenWay = EPhoneMsgOpenWay.ForceOpen,
						ViewType = EPhoneMsgViewType.Small
					};
					UiManager.Instance.OpenView(EUiViewName.PhoneMsgPanelViewSmall, param3);
					break;
				}
				case ETipsType.TipsD:
				{
					PhoneMsgPanelViewData param2 = new PhoneMsgPanelViewData
					{
						ShortMessage = phoneMsgConfig,
						NeedShowTips = false,
						OpenWay = EPhoneMsgOpenWay.ForceOpen,
						ViewType = EPhoneMsgViewType.Small
					};
					UiManager.Instance.OpenView(EUiViewName.PhoneMsgPanelViewSmall, param2);
					break;
				}
				case ETipsType.TipsE:
				{
					PhoneMsgPanelViewData param = new PhoneMsgPanelViewData
					{
						ShortMessage = phoneMsgConfig,
						NeedShowTips = true,
						NeedForceReadAllMsg = true,
						OpenWay = EPhoneMsgOpenWay.ForceOpen,
						ViewType = EPhoneMsgViewType.Small
					};
					UiManager.Instance.OpenView(EUiViewName.PhoneMsgPanelViewSmall, param);
					break;
				}
				}
			}
		}
		currentToBeNotifiedMsgArray.Clear();
	}

	private void OnPhoneMsgDialogAndBgAddNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ShortMessageItemUpdateNotify val = (ShortMessageItemUpdateNotify)msg;
		if (val != null)
		{
			PhoneMsgModel.Instance.OnPhoneMsgDialogAndBgAddNotify(val);
		}
	}

	private void OnWorldDone()
	{
		RequestAllMsg();
	}

	public void TopPanelCheckAndPlayPhoneSequence()
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.BattleView);
		if (viewByName != null && viewByName.OpenParam is BattleViewProxy battleViewProxy)
		{
			IPhoneMessageButtonImplement topPanelPhoneMsgButton = battleViewProxy.GetTopPanelPhoneMsgButton();
			if (topPanelPhoneMsgButton != null && PhoneMsgModel.Instance.CurrentToBeNotifiedMsgInSmallHeadQueue.Count != 0)
			{
				topPanelPhoneMsgButton.CheckAndPlayPhoneSequence();
			}
		}
	}

	public void TopPanelCheckAndPopHead(int clickId)
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.BattleView);
		if (viewByName != null && viewByName.OpenParam is BattleViewProxy battleViewProxy && battleViewProxy.GetTopPanelPhoneMsgButton() != null)
		{
			List<int> currentToBeNotifiedMsgInSmallHeadQueue = PhoneMsgModel.Instance.CurrentToBeNotifiedMsgInSmallHeadQueue;
			int num = currentToBeNotifiedMsgInSmallHeadQueue.IndexOf(clickId);
			if (num != -1)
			{
				currentToBeNotifiedMsgInSmallHeadQueue.RemoveAt(num);
			}
			int currentShowingMsgIdInSmallHead = PhoneMsgModel.Instance.CurrentShowingMsgIdInSmallHead;
			if (clickId == currentShowingMsgIdInSmallHead)
			{
				PhoneMsgModel.Instance.CurrentShowingMsgIdInSmallHead = 0;
			}
		}
	}

	public void RequestAllMsg()
	{
		ShortMessageInfoRequest val = ShortMessageInfoRequest.Create();
		Net.Instance.Call((ERequestMessageId)27824, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)HandleRequestAllMsgResponse, 0);
	}

	private void HandleRequestAllMsgResponse(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ShortMessageInfoResponse val = (ShortMessageInfoResponse)msg;
		if (val != null)
		{
			RepeatedField<ShortMessageInfo> shortMessageInfos = val.ShortMessageInfos;
			if (shortMessageInfos != null)
			{
				PhoneMsgModel.Instance.InitChatShow(val.BubbleId, val.ChatBgId, val.ChatThemeId, val.ChatCharmId, new List<int>((IEnumerable<int>)val.BubbleIds), new List<int>((IEnumerable<int>)val.ChatBgIds), new List<int>((IEnumerable<int>)val.ChatThemeIds), new List<int>((IEnumerable<int>)val.ChatCharmIds));
				PhoneMsgModel.Instance.AddMessages((IReadOnlyList<ShortMessageInfo>)shortMessageInfos, null, isNeedShowTips: false);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CSetOneMessageAsReadAsync_003Ed__19))]
	public UniTask<bool> SetOneMessageAsReadAsync(int shortMessageId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSetOneMessageAsReadAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.shortMessageId = shortMessageId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetOneMessageAsReadAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShortMessageReplyAsync_003Ed__20))]
	public UniTask<bool> ShortMessageReplyAsync(int shortMessageId, int talkIndex, int selectId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CShortMessageReplyAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.shortMessageId = shortMessageId;
		obj.talkIndex = talkIndex;
		obj.selectId = selectId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShortMessageReplyAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShortMessageReceiveAsync_003Ed__21))]
	public UniTask<bool> ShortMessageReceiveAsync(int shortMessageId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShortMessageReceiveAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.shortMessageId = shortMessageId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShortMessageReceiveAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateProgressOfOneMessageAsync_003Ed__22))]
	public UniTask<bool> UpdateProgressOfOneMessageAsync(int shortMessageId, int readIndex, bool isFinish)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateProgressOfOneMessageAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.shortMessageId = shortMessageId;
		obj.readIndex = readIndex;
		obj.isFinish = isFinish;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateProgressOfOneMessageAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SendChangeChatDialogAndBgRequest(int chatDialogId, int chatBgId)
	{
		ShortMessageShowChangeRequest val = ShortMessageShowChangeRequest.Create();
		val.BubbleId = chatDialogId;
		val.ChatBgId = chatBgId;
		Net.Instance.Call((ERequestMessageId)15866, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			ShortMessageShowChangeResponse val2 = (ShortMessageShowChangeResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrCode == 0)
				{
					PhoneMsgModel.Instance.CurrentUsingChatDialogId = chatDialogId;
					PhoneMsgModel.Instance.CurrentUsingChatBgId = chatBgId;
					EventSystem.Instance.Emit(EEventName.OnPhoneMsgChatShowChange);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 26988);
				}
			}
		}), 0);
	}

	public void SendChangeChatThemeRequest(int chatThemeId)
	{
		ShortMessageChatThemeChangeRequest val = ShortMessageChatThemeChangeRequest.Create();
		val.ChatThemeId = chatThemeId;
		Net.Instance.Call((ERequestMessageId)28714, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			ShortMessageChatThemeChangeResponse val2 = (ShortMessageChatThemeChangeResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrCode == 0)
				{
					PhoneMsgModel.Instance.CurrentUsingChatThemeId = chatThemeId;
					EventSystem.Instance.Emit(EEventName.OnPhoneMsgChatShowChange);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 22066);
				}
			}
		}), 0);
	}

	public void SendChangeChatCharmRequest(int chatCharmId)
	{
		ShortMessageChatCharmChangeRequest val = ShortMessageChatCharmChangeRequest.Create();
		val.ChatCharmId = chatCharmId;
		Net.Instance.Call((ERequestMessageId)16253, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			ShortMessageChatCharmChangeResponse val2 = (ShortMessageChatCharmChangeResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrCode == 0)
				{
					PhoneMsgModel.Instance.CurrentUsingChatCharmId = chatCharmId;
					EventSystem.Instance.Emit(EEventName.OnPhoneMsgChatShowChange);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 27617);
				}
			}
		}), 0);
	}

	public void OpenAttachmentImgView(int attachmentId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPhoneMessageAttachmentById.GetConfig(attachmentId, true);
		if (!config.HasValue)
		{
			return;
		}
		PhoneMessageAttachment value = config.Value;
		if (string.IsNullOrEmpty(value.AttachmentPath))
		{
			return;
		}
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		value = config.Value;
		string attachmentPathMaleVariant = value.AttachmentPathMaleVariant;
		value = config.Value;
		string type = value.Type;
		if (type == EAttachmentType.Image.ToEnumString())
		{
			InfoDisplayModel.Instance.SetCurrentShowAttachmentType(EAttachmentType.Image);
			if (string.IsNullOrEmpty(attachmentPathMaleVariant))
			{
				value = config.Value;
				attachmentPathMaleVariant = value.AttachmentPath;
			}
			else
			{
				string text;
				if (!flag)
				{
					value = config.Value;
					text = value.AttachmentPath;
				}
				else
				{
					value = config.Value;
					text = value.AttachmentPathMaleVariant;
				}
				attachmentPathMaleVariant = text;
			}
			InfoDisplayModel.Instance.SetCurrentOpenInformationTexture(attachmentPathMaleVariant);
		}
		else
		{
			if (!(type == EAttachmentType.Spine.ToEnumString()))
			{
				if (type == EAttachmentType.Mp4.ToEnumString())
				{
					InfoDisplayModel.Instance.SetCurrentShowAttachmentType(EAttachmentType.Mp4);
					Log.Instance.Error((ELogModule)319, (ELogAuthor)44, "尚未支持附件类型为 " + type + ",的放大功能。 附件Id: " + attachmentId, default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					Log.Instance.Error((ELogModule)319, (ELogAuthor)44, "未知的附件类型 " + type + ", 附件Id: " + attachmentId, default(ReadOnlySpan<(string, object)>));
				}
				return;
			}
			string currentShowSpineAtlasPath = "";
			string currentShowSpineDataPath = "";
			if (string.IsNullOrEmpty(attachmentPathMaleVariant))
			{
				value = config.Value;
				string[] array = value.AttachmentPath.Split(',');
				if (array.Length >= 2)
				{
					currentShowSpineAtlasPath = array[0];
					currentShowSpineDataPath = array[1];
				}
				InfoDisplayModel.Instance.SetAnimName("idle");
			}
			else
			{
				string text2;
				if (!flag)
				{
					value = config.Value;
					text2 = value.AttachmentPath;
				}
				else
				{
					value = config.Value;
					text2 = value.AttachmentPathMaleVariant;
				}
				attachmentPathMaleVariant = text2;
				string animName = (flag ? "nan" : "nv");
				value = config.Value;
				string[] array2 = value.AttachmentPath.Split(',');
				if (array2.Length >= 2)
				{
					currentShowSpineAtlasPath = array2[0];
					currentShowSpineDataPath = array2[1];
				}
				InfoDisplayModel.Instance.SetAnimName(animName);
			}
			InfoDisplayModel.Instance.SetCurrentShowSpineAtlasPath(currentShowSpineAtlasPath);
			InfoDisplayModel.Instance.SetCurrentShowSpineDataPath(currentShowSpineDataPath);
			InfoDisplayModel.Instance.SetCurrentShowAttachmentType(EAttachmentType.Spine);
		}
		InfoDisplayController.Instance.OpenInfoDisplayAttachmentBigImgView();
	}

	public static PhoneMsgController GetOrCreateInstance()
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
		_Instance = new PhoneMsgController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhoneMsgController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
