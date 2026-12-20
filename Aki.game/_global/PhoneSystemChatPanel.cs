using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Module.Plot.PlotView.PlotComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhoneSystemChatPanel : UiPanelBase
{
	private enum EComponent
	{
		NameText,
		DescriptionText,
		GroupPanel,
		GroupNumberText,
		ChatScrollView,
		ChatContent,
		ChatBackgroundTexture,
		ChatLeftTemplateItem,
		ChatRightTemplateItem,
		ChatTipsTemplateItem,
		ChatTaskTemplateItem,
		ChatBirthdayTemplateItem,
		ChatRewardTemplateItem,
		ChatEndLineTemplateItem,
		BtnMask,
		TexChatBgDefault,
		NaviBtnBlank,
		TexModelT,
		SprTxtNameBg,
		SprTxtDescri,
		SprBg,
		PnlContentSkinT
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass102_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CAddSelectOptionTask_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass102_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0044: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass102_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.SelectOptionAsync(obj.chatItemIndex, obj.selectedIndex);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CAddSelectOptionTask_003Eb__0_003Ed>(ref val2, ref this);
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

		public PhoneSystemChatPanel _003C_003E4__this;

		public int chatItemIndex;

		public int selectedIndex;

		[AsyncStateMachine(typeof(_003C_003CAddSelectOptionTask_003Eb__0_003Ed))]
		internal UniTask _003CAddSelectOptionTask_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CAddSelectOptionTask_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CAddSelectOptionTask_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAnswerItemHideOptionAsync_003Ed__105 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemChatPanel _003C_003E4__this;

		public int chatItemIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemChatPanel phoneSystemChatPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b4;
				}
				ISyncGridProxy proxyByDisplayIndex = phoneSystemChatPanel.ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatItemIndex);
				if (proxyByDisplayIndex != null)
				{
					if (!phoneSystemChatPanel.CompareContentAndViewPort())
					{
						phoneSystemChatPanel.NeedCheckAdapt = true;
						UUIVerticalLayout? verticalLayout = phoneSystemChatPanel.GetVerticalLayout(5);
						if (verticalLayout != null)
						{
							verticalLayout.SetHeightFitToChildren(false);
						}
					}
					if (proxyByDisplayIndex is PhoneMsgSelfChatItem phoneMsgSelfChatItem)
					{
						UniTask val2 = phoneMsgSelfChatItem.PlayOptionHideAnimationAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAnswerItemHideOptionAsync_003Ed__105>(ref val, ref this);
							return;
						}
						goto IL_00b4;
					}
				}
				goto end_IL_000e;
				IL_00b4:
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
	private struct _003CAnswerItemShowChatContentAsync_003Ed__108 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemChatPanel _003C_003E4__this;

		public int chatItemIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemChatPanel phoneSystemChatPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0114;
				}
				ISyncGridProxy proxyByDisplayIndex = phoneSystemChatPanel.ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatItemIndex);
				if (proxyByDisplayIndex != null && phoneSystemChatPanel.DisplayData != null)
				{
					PhoneMsgChatData phoneMsgChatData = phoneSystemChatPanel.DisplayData.ChatDataList[chatItemIndex];
					if (phoneMsgChatData != null && proxyByDisplayIndex is PhoneMsgSelfChatItem phoneMsgSelfChatItem)
					{
						if (phoneSystemChatPanel.DisplayedChatScrollViewDataList[chatItemIndex] is SelfChatGridData selfChatGridData)
						{
							selfChatGridData.Data = phoneMsgChatData;
						}
						phoneMsgSelfChatItem.Refresh(phoneMsgChatData);
						if (phoneSystemChatPanel.OnAfterOneMsgShow != null)
						{
							string lastChatTextByDisplayData = PhoneMsgModel.Instance.GetLastChatTextByDisplayData(phoneSystemChatPanel.DisplayData);
							phoneSystemChatPanel.OnAfterOneMsgShow(lastChatTextByDisplayData);
						}
						UniTask val2 = phoneMsgSelfChatItem.PlayChatContentAnimationAsync(afterAnswer: true);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAnswerItemShowChatContentAsync_003Ed__108>(ref val, ref this);
							return;
						}
						goto IL_0114;
					}
				}
				goto end_IL_000e;
				IL_0114:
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
	private struct _003CCreateTitle2AndPlayAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemChatPanel _003C_003E4__this;

		public string prefabPath;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemChatPanel phoneSystemChatPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phoneSystemChatPanel.title2pre.CreateThenShowByPathAsync(prefabPath, parentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTitle2AndPlayAsync_003Ed__45>(ref val2, ref this);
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
				UUIItem rootItem = phoneSystemChatPanel.title2pre.GetRootItem();
				if (rootItem != null && ((UnrealObject)rootItem).IsValid())
				{
					phoneSystemChatPanel.title2SeqPlayer?.Clear();
					phoneSystemChatPanel.title2SeqPlayer = new LevelSequencePlayer(rootItem);
					phoneSystemChatPanel.title2SeqPlayer.PlayLevelSequenceByName("Idle");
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
	private struct _003CHandleLastData_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemChatPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemChatPanel phoneSystemChatPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0075;
				}
				if (phoneSystemChatPanel.DisplayData != null)
				{
					UniTask val2 = phoneSystemChatPanel.UpdateProgressToServerAsync(phoneSystemChatPanel.DisplayData);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleLastData_003Ed__54>(ref val, ref this);
						return;
					}
					goto IL_0075;
				}
				goto end_IL_000e;
				IL_0075:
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
	private struct _003CPlayScrollTweenAnimationAsync_003Ed__115 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemChatPanel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Expected Obj, but got Unknown
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemChatPanel CS_0024_003C_003E8__locals12 = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (CS_0024_003C_003E8__locals12.ScrollTweenHandle != null)
					{
						CS_0024_003C_003E8__locals12.SkipPlayScrollTweenAnimation();
					}
					CS_0024_003C_003E8__locals12.NeedScrollTween = true;
					CS_0024_003C_003E8__locals12.NeedScrollOnNextTick = true;
					CS_0024_003C_003E8__locals12.NeedScrollToIndex = CS_0024_003C_003E8__locals12.DisplayedChatScrollViewDataList.Count - 1;
					float num2 = ((UUIScrollViewComponent)CS_0024_003C_003E8__locals12.GetScrollViewWithScrollbar(4)).ScrollToDuration * 1000f;
					CS_0024_003C_003E8__locals12.ScrollTweenCustomPromise = new CustomPromise<bool>();
					CS_0024_003C_003E8__locals12.ScrollTweenHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float delta) =>
					{
						CS_0024_003C_003E8__locals12.ScrollTweenCustomPromise.SetResult(true);
						CS_0024_003C_003E8__locals12.ScrollTweenHandle = null;
					}), num2, (Stat)null, (string)null, true, 1f);
					val = CS_0024_003C_003E8__locals12.ScrollTweenCustomPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayScrollTweenAnimationAsync_003Ed__115>(ref val, ref this);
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
	private struct _003CReceiveRewardAsync_003Ed__114 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemChatPanel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemChatPanel phoneSystemChatPanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0088;
				}
				if (phoneSystemChatPanel.DisplayData != null)
				{
					val = PhoneMsgController.Instance.ShortMessageReceiveAsync(phoneSystemChatPanel.DisplayData.ShortMsgId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CReceiveRewardAsync_003Ed__114>(ref val, ref this);
						return;
					}
					goto IL_0088;
				}
				goto end_IL_000e;
				IL_0088:
				if (val.GetResult())
				{
					List<PhoneMsgChatData> chatDataList = phoneSystemChatPanel.DisplayData.ChatDataList;
					if (chatDataList != null)
					{
						PhoneMsgChatData phoneMsgChatData = chatDataList[chatDataList.Count - 1];
						if (phoneMsgChatData != null && phoneMsgChatData.ChatContentType == EPhoneMsgContentType.Tips && phoneMsgChatData.ContentType == EChatMsgType.Reward)
						{
							phoneMsgChatData.IsFinish = true;
							ISyncGridProxy proxyByDisplayIndex = phoneSystemChatPanel.ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatDataList.Count - 1);
							if (proxyByDisplayIndex != null)
							{
								(proxyByDisplayIndex as RewardChatItem)?.Refresh(phoneMsgChatData);
							}
						}
					}
				}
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
	private struct _003CSelectOptionAsync_003Ed__103 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemChatPanel _003C_003E4__this;

		public int chatItemIndex;

		public int selectedIndex;

		private int _003CtalkItemIndex_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemChatPanel phoneSystemChatPanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0104;
				}
				if (phoneSystemChatPanel.DisplayData != null)
				{
					PhoneMsgChatData phoneMsgChatData = phoneSystemChatPanel.DisplayData.ChatDataList[chatItemIndex];
					if (phoneMsgChatData != null)
					{
						ITalkItem talkItem = phoneMsgChatData.TalkItem;
						if (talkItem != null)
						{
							int? num2 = talkItem.Id;
							if (num2.HasValue && phoneSystemChatPanel.DisplayData.IdToIndexMap.TryGetValue(num2.Value, out _003CtalkItemIndex_003E5__2))
							{
								val = PhoneMsgController.Instance.ShortMessageReplyAsync(phoneSystemChatPanel.DisplayData.ShortMsgId, _003CtalkItemIndex_003E5__2, selectedIndex).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSelectOptionAsync_003Ed__103>(ref val, ref this);
									return;
								}
								goto IL_0104;
							}
						}
					}
				}
				goto end_IL_000e;
				IL_0104:
				val.GetResult();
				phoneSystemChatPanel.DisplayData.OptionSelectedMap[_003CtalkItemIndex_003E5__2] = selectedIndex;
				PhoneMsgModel.Instance.ProcessAfterAnswer(phoneSystemChatPanel.DisplayData, _003CtalkItemIndex_003E5__2);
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
	private struct _003CShowActivityAnimationAsync_003Ed__86 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemChatPanel _003C_003E4__this;

		public int chatIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemChatPanel phoneSystemChatPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c0;
				}
				if (phoneSystemChatPanel.ChatMultiTemplateComponent.GetTemplateIndexByDisplayIndex(chatIndex) == 7 && phoneSystemChatPanel.ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatIndex) is ActivityChatItem activityChatItem)
				{
					UniTask val2 = UniTask.WhenAll(new UniTask[2]
					{
						activityChatItem.PlayActivityAnimationAsync(),
						phoneSystemChatPanel.PlayScrollTweenAnimationAsync()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowActivityAnimationAsync_003Ed__86>(ref val, ref this);
						return;
					}
					goto IL_00c0;
				}
				goto end_IL_000e;
				IL_00c0:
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
	private struct _003CShowBirthdayAnimationAsync_003Ed__80 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemChatPanel _003C_003E4__this;

		public int chatIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemChatPanel phoneSystemChatPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c0;
				}
				if (phoneSystemChatPanel.ChatMultiTemplateComponent.GetTemplateIndexByDisplayIndex(chatIndex) == 4 && phoneSystemChatPanel.ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatIndex) is BirthdayChatItem birthdayChatItem)
				{
					UniTask val2 = UniTask.WhenAll(new UniTask[2]
					{
						birthdayChatItem.PlayBirthdayAnimationAsync(),
						phoneSystemChatPanel.PlayScrollTweenAnimationAsync()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowBirthdayAnimationAsync_003Ed__80>(ref val, ref this);
						return;
					}
					goto IL_00c0;
				}
				goto end_IL_000e;
				IL_00c0:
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
	private struct _003CShowEndLineAsync_003Ed__89 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemChatPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemChatPanel phoneSystemChatPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					EndLineChatGridData endLineChatGridData = new EndLineChatGridData(data: true);
					phoneSystemChatPanel.DisplayedChatScrollViewDataList.Add(endLineChatGridData);
					phoneSystemChatPanel.ChatMultiTemplateComponent.AddItem(endLineChatGridData);
					UniTask val = phoneSystemChatPanel.PlayScrollTweenAnimationAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowEndLineAsync_003Ed__89>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowInputtingAnimationAsync_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemChatPanel _003C_003E4__this;

		public int chatIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemChatPanel phoneSystemChatPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00eb;
				}
				phoneSystemChatPanel.IsInInputtingAnimation = true;
				phoneSystemChatPanel.InputtingAnimationChatIndex = chatIndex;
				if (phoneSystemChatPanel.ChatMultiTemplateComponent.GetTemplateIndexByDisplayIndex(chatIndex) == 0 && phoneSystemChatPanel.ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatIndex) is PhoneMsgOtherChatItem phoneMsgOtherChatItem)
				{
					float num2 = phoneMsgOtherChatItem.GetScrollWaitTime();
					if (num2 <= 0f)
					{
						num2 = 1000f;
					}
					UniTask val2 = UniTask.WhenAll(new UniTask[2]
					{
						phoneMsgOtherChatItem.PlayInputtingAnimationAsync(num2),
						phoneSystemChatPanel.PlayScrollTweenAnimationAsync()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowInputtingAnimationAsync_003Ed__68>(ref val, ref this);
						return;
					}
					goto IL_00eb;
				}
				goto end_IL_000e;
				IL_00eb:
				val.GetResult();
				phoneSystemChatPanel.IsInInputtingAnimation = false;
				phoneSystemChatPanel.InputtingAnimationChatIndex = -1;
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
	private struct _003CShowRewardAnimationAsync_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemChatPanel _003C_003E4__this;

		public int chatIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemChatPanel phoneSystemChatPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c0;
				}
				if (phoneSystemChatPanel.ChatMultiTemplateComponent.GetTemplateIndexByDisplayIndex(chatIndex) == 5 && phoneSystemChatPanel.ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatIndex) is RewardChatItem rewardChatItem)
				{
					UniTask val2 = UniTask.WhenAll(new UniTask[2]
					{
						rewardChatItem.PlayRewardAnimationAsync(),
						phoneSystemChatPanel.PlayScrollTweenAnimationAsync()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowRewardAnimationAsync_003Ed__77>(ref val, ref this);
						return;
					}
					goto IL_00c0;
				}
				goto end_IL_000e;
				IL_00c0:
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
	private struct _003CShowSpeakerContentAnimationAsync_003Ed__71 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemChatPanel _003C_003E4__this;

		public int chatIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemChatPanel phoneSystemChatPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0115;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01aa;
				}
				EChatTemplateType templateIndexByDisplayIndex = (EChatTemplateType)phoneSystemChatPanel.ChatMultiTemplateComponent.GetTemplateIndexByDisplayIndex(chatIndex);
				if (templateIndexByDisplayIndex == EChatTemplateType.Other || templateIndexByDisplayIndex == EChatTemplateType.Self)
				{
					ISyncGridProxy proxyByDisplayIndex = phoneSystemChatPanel.ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatIndex);
					if (phoneSystemChatPanel.OnAfterOneMsgShow != null)
					{
						string lastChatTextByDisplayData = PhoneMsgModel.Instance.GetLastChatTextByDisplayData(phoneSystemChatPanel.DisplayData);
						phoneSystemChatPanel.OnAfterOneMsgShow(lastChatTextByDisplayData);
					}
					UniTask val2;
					if (templateIndexByDisplayIndex != EChatTemplateType.Other)
					{
						if (templateIndexByDisplayIndex == EChatTemplateType.Self && proxyByDisplayIndex is PhoneMsgSelfChatItem phoneMsgSelfChatItem)
						{
							val2 = UniTask.WhenAll(new UniTask[2]
							{
								phoneSystemChatPanel.PlayScrollTweenAnimationAsync(),
								phoneMsgSelfChatItem.PlayChatContentAnimationAsync()
							});
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowSpeakerContentAnimationAsync_003Ed__71>(ref val, ref this);
								return;
							}
							goto IL_01aa;
						}
					}
					else if (proxyByDisplayIndex is PhoneMsgOtherChatItem phoneMsgOtherChatItem)
					{
						phoneMsgOtherChatItem.RefreshDisplayItem();
						val2 = UniTask.WhenAll(new UniTask[2]
						{
							phoneSystemChatPanel.PlayScrollTweenAnimationAsync(),
							phoneMsgOtherChatItem.PlayChatContentAnimationAsync()
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowSpeakerContentAnimationAsync_003Ed__71>(ref val, ref this);
							return;
						}
						goto IL_0115;
					}
				}
				goto end_IL_000e;
				IL_0115:
				val.GetResult();
				goto end_IL_000e;
				IL_01aa:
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
	private struct _003CShowSystemTipsAnimationAsync_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemChatPanel _003C_003E4__this;

		public int chatIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemChatPanel phoneSystemChatPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c0;
				}
				if (phoneSystemChatPanel.ChatMultiTemplateComponent.GetTemplateIndexByDisplayIndex(chatIndex) == 2 && phoneSystemChatPanel.ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatIndex) is TipsChatItem tipsChatItem)
				{
					UniTask val2 = UniTask.WhenAll(new UniTask[2]
					{
						tipsChatItem.PlayTipsAnimationAsync(),
						phoneSystemChatPanel.PlayScrollTweenAnimationAsync()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowSystemTipsAnimationAsync_003Ed__74>(ref val, ref this);
						return;
					}
					goto IL_00c0;
				}
				goto end_IL_000e;
				IL_00c0:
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
	private struct _003CShowTaskAnimationAsync_003Ed__83 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemChatPanel _003C_003E4__this;

		public int chatIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemChatPanel phoneSystemChatPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c0;
				}
				if (phoneSystemChatPanel.ChatMultiTemplateComponent.GetTemplateIndexByDisplayIndex(chatIndex) == 3 && phoneSystemChatPanel.ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatIndex) is TaskChatItem taskChatItem)
				{
					UniTask val2 = UniTask.WhenAll(new UniTask[2]
					{
						taskChatItem.PlayTaskAnimationAsync(),
						phoneSystemChatPanel.PlayScrollTweenAnimationAsync()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowTaskAnimationAsync_003Ed__83>(ref val, ref this);
						return;
					}
					goto IL_00c0;
				}
				goto end_IL_000e;
				IL_00c0:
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
	private struct _003CUpdateProgressToServerAsync_003Ed__99 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShortMessageDisplayData displayData;

		private bool _003CisFinish_003E5__2;

		private int _003CmessageId_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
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
						goto IL_0113;
					}
					_003CisFinish_003E5__2 = displayData.IsFinished();
					_003CmessageId_003E5__3 = displayData.ShortMsgId;
					val = PhoneMsgController.Instance.UpdateProgressOfOneMessageAsync(_003CmessageId_003E5__3, displayData.ReadIndex, _003CisFinish_003E5__2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateProgressToServerAsync_003Ed__99>(ref val, ref this);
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
				if (_003CisFinish_003E5__2)
				{
					val = PhoneMsgController.Instance.SetOneMessageAsReadAsync(_003CmessageId_003E5__3).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateProgressToServerAsync_003Ed__99>(ref val, ref this);
						return;
					}
					goto IL_0113;
				}
				goto end_IL_0007;
				IL_0113:
				val.GetResult();
				end_IL_0007:;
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

	private ShortMessageDisplayData? DisplayData;

	private readonly List<IMultiTemplateGridData> DisplayedChatScrollViewDataList = new List<IMultiTemplateGridData>();

	private Ticker? Ticker;

	private bool NeedScrollOnNextTick;

	private bool ReadyToScroll;

	private bool NeedScrollTween;

	private bool NeedCheckAdapt;

	private bool NeedScrollToEndOnLateTick;

	private int NeedScrollToIndex = -1;

	private bool IsPlaying;

	private bool IsBigView;

	private bool IsInInputtingAnimation;

	private int InputtingAnimationChatIndex = -1;

	private TimerHandle? ScrollTweenHandle;

	private CustomPromise<bool>? ScrollTweenCustomPromise;

	private EFavorPlayerStatus CurPlayerStatus = EFavorPlayerStatus.Stop;

	private PhoneMsgAudioComponent? VoiceAudioComp;

	private UUIScrollViewWithScrollbarComponent? ScrollComponent;

	private int CurPlayingVoiceItemIndex = -1;

	private bool IsNeedJump;

	private IPhoneMsgChatItem? CurPlayingChatItemProxy;

	private UiPanelBase? title2pre;

	private string? title2prepath = "";

	private LevelSequencePlayer? title2SeqPlayer;

	private MultiTemplateComponent? ChatMultiTemplateComponent;

	public Action<string>? OnAfterOneMsgShow;

	public Action<int>? OnMsgReadFinished;

	public bool GetIsPlaying => IsPlaying;

	private void OnClickedBtnMask()
	{
		if (!IsPlaying || !IsInInputtingAnimation)
		{
			return;
		}
		IsInInputtingAnimation = false;
		int inputtingAnimationChatIndex = InputtingAnimationChatIndex;
		InputtingAnimationChatIndex = -1;
		if (inputtingAnimationChatIndex >= 0 && ChatMultiTemplateComponent.GetTemplateIndexByDisplayIndex(inputtingAnimationChatIndex) == 0)
		{
			ISyncGridProxy proxyByDisplayIndex = ChatMultiTemplateComponent.GetProxyByDisplayIndex(inputtingAnimationChatIndex);
			if (proxyByDisplayIndex != null && proxyByDisplayIndex is PhoneMsgOtherChatItem phoneMsgOtherChatItem)
			{
				phoneMsgOtherChatItem.SkipInputtingAnimationTask();
			}
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIScrollViewWithScrollbarComponent)),
			(5, typeof(UUIVerticalLayout)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIButtonComponent)),
			(15, typeof(UUITexture)),
			(16, typeof(UUIItem)),
			(17, typeof(UUITexture)),
			(18, typeof(UUISprite)),
			(19, typeof(UUISprite)),
			(20, typeof(UUISprite)),
			(21, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (14, new Action(OnClickedBtnMask)) };
	}

	protected override void OnStart()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, UUIItem> dictionary = new Dictionary<int, UUIItem> { 
		{
			0,
			GetItem(0)
		} };
		dictionary[0] = GetItem(7);
		dictionary[1] = GetItem(8);
		dictionary[2] = GetItem(9);
		dictionary[3] = GetItem(10);
		dictionary[4] = GetItem(11);
		dictionary[5] = GetItem(12);
		dictionary[6] = GetItem(13);
		dictionary[7] = GetItem(10);
		ChatMultiTemplateComponent = new MultiTemplateComponent(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetVerticalLayout(5)).RootUIComp), dictionary);
		((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(true);
		EventSystem.Instance.Add(EEventName.OnPhoneMsgChatShowChange, (Action)RefreshChatBgShow);
		EventSystem.Instance.Add(EEventName.OnPhoneMsgChatShowChange, (Action)RefreshChatThemeShow);
		UUIText? text = GetText(0);
		text.bGameRichText = true;
		text.richText = true;
		VoiceAudioComp = new PhoneMsgAudioComponent();
		VoiceAudioComp.Init(new PlotTextAudioComponentContext
		{
			OnAudioStartDelegate = OnVoiceAudioStart,
			OnAudioEndDelegate = OnVoiceAudioEnd,
			OnAudioLoadTimeoutDelegate = OnVoiceAudioLoadTimeout
		});
		ScrollComponent = GetScrollViewWithScrollbar(4);
		if (ScrollComponent != null)
		{
			((UUIScrollViewComponent)ScrollComponent).SetCanScroll(true);
			((UUIScrollViewComponent)ScrollComponent).SetRayCastTargetForScrollView(true);
			((UUIScrollViewComponent)ScrollComponent).OnScrollViewDownUpCallback.Bind((Action<ULGUIPointerEventData>)OnScrollViewPointerUp);
		}
	}

	protected override void OnBeforeShow()
	{
		Ticker = TickSystem.Instance.Add((Action<float>)OnTick, "PhoneSystemChatPanel", (ETickingGroup)0, true, 0, true);
		((ULGUIBehaviour)GetScrollViewWithScrollbar(4)).OnLateUpdate.Bind((Action<float>)OnLateTick);
		RefreshChatBgShow();
		RefreshChatThemeShow();
	}

	protected override void OnBeforeHide()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		HandleLastData();
		CheckToRemoveTicker();
		((FScriptDelegate)((ULGUIBehaviour)GetScrollViewWithScrollbar(4)).OnLateUpdate).Unbind();
		UUIScrollViewWithScrollbarComponent? scrollComponent = ScrollComponent;
		if (scrollComponent != null)
		{
			((FScriptDelegate)((UUIScrollViewComponent)scrollComponent).OnScrollViewDownUpCallback).Unbind();
		}
		StopVoice();
	}

	public void SetIsBigView(bool isbig)
	{
		IsBigView = isbig;
	}

	protected override void OnBeforeDestroy()
	{
		Reset();
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgChatShowChange, (Action)RefreshChatBgShow);
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgChatShowChange, (Action)RefreshChatThemeShow);
		CheckToRemoveTicker();
		title2SeqPlayer?.Clear();
		title2SeqPlayer = null;
	}

	private void OnTick(float deltaTime)
	{
		if (ReadyToScroll)
		{
			ScrollToChatItem(NeedScrollToIndex, NeedScrollTween);
			ReadyToScroll = false;
		}
	}

	private void OnLateTick(float _)
	{
		if (NeedScrollToEndOnLateTick)
		{
			GetScrollViewWithScrollbar(4).ScrollToEnd();
			NeedScrollToEndOnLateTick = false;
			NeedScrollOnNextTick = false;
			ReadyToScroll = false;
		}
		if (NeedScrollOnNextTick)
		{
			ReadyToScroll = true;
			NeedScrollOnNextTick = false;
		}
		if (NeedCheckAdapt && CheckLastItemOutOfContent())
		{
			UUIVerticalLayout? verticalLayout = GetVerticalLayout(5);
			if (verticalLayout != null)
			{
				verticalLayout.SetHeightFitToChildren(true);
			}
			NeedCheckAdapt = false;
		}
	}

	private bool CompareContentAndViewPort()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(4);
		if (scrollViewWithScrollbar == null || !((UnrealObject)scrollViewWithScrollbar).IsValid())
		{
			return false;
		}
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(5);
		Nullable val = ((verticalLayout != null) ? new Nullable(((ULGUIBehaviour)verticalLayout).RootUIComp) : ((Nullable)null));
		if (!val.HasValue || !val.HasValue)
		{
			return false;
		}
		float height = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().GetHeight();
		return val.Value.Get().GetHeight() < height;
	}

	private bool CheckLastItemOutOfContent()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(5);
		Nullable val = ((verticalLayout != null) ? new Nullable(((ULGUIBehaviour)verticalLayout).RootUIComp) : ((Nullable)null));
		if (!val.HasValue || !val.HasValue)
		{
			return false;
		}
		UUIItem val2 = ChatMultiTemplateComponent?.GetItemByDisplayIndex(DisplayedChatScrollViewDataList.Count - 1);
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			return false;
		}
		float height = val.Value.Get().GetHeight();
		FTransform relativeTransform = ((USceneComponent)val2).GetRelativeTransform();
		return relativeTransform.GetLocation().Y + val2.GetLocalSpaceBottom() < 0f - height;
	}

	private void RefreshChatBgShow()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		int currentUsingChatBgId = PhoneMsgModel.Instance.CurrentUsingChatBgId;
		Nullable chatBgConfig = PhoneMsgConfig.Instance.GetChatBgConfig(currentUsingChatBgId);
		if (chatBgConfig.HasValue)
		{
			ChatBg value = chatBgConfig.Value;
			string chatBgPathBig = value.ChatBgPathBig;
			SetTextureByPath(chatBgPathBig, GetTexture(6));
		}
	}

	private void RefreshChatThemeShow()
	{
		RefreshByTheme(PhoneMsgModel.Instance.CurrentUsingChatThemeId);
	}

	private bool ShouldShowSignature()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (DisplayData == null)
		{
			return false;
		}
		Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(DisplayData.ShortMsgId);
		if (!phoneMsgConfig.HasValue)
		{
			return false;
		}
		PhoneMsgModel instance = PhoneMsgModel.Instance;
		ShortMessage value = phoneMsgConfig.Value;
		Nullable chatPartnerConfigNew = instance.GetChatPartnerConfigNew(value.WhichChat);
		if (!chatPartnerConfigNew.HasValue)
		{
			return false;
		}
		ChatPartner value2 = chatPartnerConfigNew.Value;
		if (!value2.IsGroupChat)
		{
			value2 = chatPartnerConfigNew.Value;
			return !string.IsNullOrEmpty(value2.Desc);
		}
		return false;
	}

	private void RefreshByTheme(int themeId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatThemeConfig = PhoneMsgConfig.Instance.GetChatThemeConfig(themeId);
		ChatTheme value;
		string text;
		if (!IsBigView)
		{
			value = chatThemeConfig.Value;
			text = value.BgTitleSmall2;
		}
		else
		{
			value = chatThemeConfig.Value;
			text = value.BgTitle2;
		}
		string text2 = text;
		string text3;
		if (!IsBigView)
		{
			value = chatThemeConfig.Value;
			text3 = value.PrefabTitleSmall2;
		}
		else
		{
			value = chatThemeConfig.Value;
			text3 = value.PrefabTitle2;
		}
		string text4 = text3;
		UUITexture texture = GetTexture(17);
		UUIItem item = GetItem(21);
		if (text2 != "" && texture != null)
		{
			SetTextureByPath(text2, texture);
			title2pre?.SetActive(visibility: false);
		}
		else if (text4 != "" && item != null)
		{
			if (title2prepath != text4)
			{
				title2pre?.Destroy();
				title2pre = new UiPanelBase();
				CreateTitle2AndPlayAsync(text4, item);
				title2prepath = text4;
			}
			title2pre?.SetActive(visibility: true);
			if (texture != null)
			{
				SetTextureByPath(PhoneMsgModel.Instance.GetEmptyTexturePath(), texture);
			}
		}
		value = chatThemeConfig.Value;
		string txtTitle = value.TxtTitle2;
		UUIText text5 = GetText(0);
		if (text5 != null && txtTitle != "")
		{
			((UUIItem)text5).SetColor(FColor.FromHex(txtTitle));
		}
		value = chatThemeConfig.Value;
		string bgName = value.BgName;
		UUISprite sprite = GetSprite(18);
		if (sprite != null && bgName != "")
		{
			SetSpriteByPath(bgName, sprite, setSize: false);
			((UUIItem)sprite).SetUIActive(true);
		}
		else
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		value = chatThemeConfig.Value;
		string bgDescri = value.BgDescri;
		UUISprite sprite2 = GetSprite(19);
		if (sprite2 != null && bgDescri != "")
		{
			SetSpriteByPath(bgDescri, sprite2, setSize: false);
			((UUIItem)sprite2).SetUIActive(ShouldShowSignature());
		}
		else if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
		value = chatThemeConfig.Value;
		string txtDescri = value.TxtDescri;
		UUIText text6 = GetText(1);
		if (text6 != null && txtDescri != "")
		{
			((UUIItem)text6).SetColor(FColor.FromHex(txtDescri));
		}
		value = chatThemeConfig.Value;
		string txtGroup = value.TxtGroup;
		UUIText text7 = GetText(3);
		if (text7 != null && txtGroup != "")
		{
			((UUIItem)text7).SetColor(FColor.FromHex(txtGroup));
		}
		value = chatThemeConfig.Value;
		string bgGroupChat = value.BgGroupChat;
		UUISprite sprite3 = GetSprite(20);
		if (sprite3 != null && bgGroupChat != "")
		{
			SetSpriteByPath(bgGroupChat, sprite3, setSize: false);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateTitle2AndPlayAsync_003Ed__45))]
	private UniTask CreateTitle2AndPlayAsync(string prefabPath, UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTitle2AndPlayAsync_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.prefabPath = prefabPath;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTitle2AndPlayAsync_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CheckNaviBtnBlankShow()
	{
		if (DisplayData.ChatDataList.Count > 0 && DisplayData.ChatDataList[DisplayData.ChatDataList.Count - 1] != null)
		{
			bool uIActive = !DisplayData.IsLastFocusableItem();
			UUIItem? item = GetItem(16);
			if (item != null)
			{
				item.SetUIActive(uIActive);
			}
		}
	}

	private void CheckToRemoveTicker()
	{
		if (Ticker != null)
		{
			TickSystem.Instance.Remove(Ticker.Id);
			Ticker = null;
		}
	}

	public void UpdateChatDialogData()
	{
		if (DisplayData != null)
		{
			List<PhoneMsgChatData> chatDataList = DisplayData.ChatDataList;
			int count = chatDataList.Count;
			for (int i = 0; i < count; i++)
			{
				chatDataList[i].ChatDialogId = DisplayData.ChatDialogId;
			}
		}
	}

	public void UpdateChatScrollViewData()
	{
		if (DisplayData == null)
		{
			return;
		}
		List<PhoneMsgChatData> chatDataList = DisplayData.ChatDataList;
		DisplayedChatScrollViewDataList.Clear();
		int readIndex = DisplayData.ReadIndex;
		int num = ((readIndex < 0) ? readIndex : (chatDataList.Count - 1));
		DisplayData.ReadIndex = num;
		if (num < 0)
		{
			return;
		}
		for (int i = 0; i <= num; i++)
		{
			PhoneMsgChatData data = chatDataList[i];
			IMultiTemplateGridData multiTemplateGridData = CreateChatData(data);
			if (multiTemplateGridData != null)
			{
				DisplayedChatScrollViewDataList.Add(multiTemplateGridData);
			}
		}
		if (DisplayData.IsFinished())
		{
			EndLineChatGridData item = new EndLineChatGridData(data: true);
			DisplayedChatScrollViewDataList.Add(item);
		}
	}

	public void RefreshChatShow()
	{
		UpdateChatDialogData();
		RefreshChatDialog();
		RefreshChatBg();
	}

	private void RefreshChatDialog()
	{
		if (((DisplayData != null && DisplayData.ChatDialogId != 0) ? 1 : 0) > (false ? 1 : 0))
		{
			ShowReadChatContents();
		}
	}

	private void RefreshChatBg()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		int num = ((DisplayData != null) ? DisplayData.ChatBgId : 0);
		if (num > 0)
		{
			Nullable chatBgConfig = PhoneMsgConfig.Instance.GetChatBgConfig(num);
			if (chatBgConfig.HasValue)
			{
				ChatBg value = chatBgConfig.Value;
				string chatBgPathBig = value.ChatBgPathBig;
				SetTextureByPath(chatBgPathBig, GetTexture(6));
			}
		}
	}

	public void RefreshByData(ShortMessageDisplayData displayData)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (DisplayData != null)
		{
			HandleLastData();
		}
		Reset();
		DisplayData = displayData;
		RefreshOtherInfo();
		UpdateChatScrollViewData();
		ShowReadChatContents();
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(5);
		if (verticalLayout != null)
		{
			verticalLayout.SetHeightFitToChildren(true);
		}
		UpdateProgressToServerAsync(DisplayData);
		bool flag = DisplayData.IsAllChatRead();
		if (DisplayData.ReadIndex < 0 && !flag)
		{
			AddMaskEnableTask();
			AddAllMessageTasks();
			AddMaskDisableTask();
		}
		else
		{
			DisplayData.ReadIndex = DisplayData.ChatDataList.Count - 1;
			CheckNaviBtnBlankShow();
		}
	}

	[AsyncStateMachine(typeof(_003CHandleLastData_003Ed__54))]
	private UniTask HandleLastData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleLastData_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleLastData_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Reset()
	{
		StopVoice();
		CancelAllAsyncTask();
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(4);
		if (scrollViewWithScrollbar != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetCanScroll(true);
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = GetScrollViewWithScrollbar(4);
		if (scrollViewWithScrollbar2 != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar2).SetRayCastTargetForScrollView(true);
		}
		IsPlaying = false;
		NeedScrollOnNextTick = false;
		NeedScrollTween = false;
		ReadyToScroll = false;
		NeedCheckAdapt = false;
		NeedScrollToEndOnLateTick = false;
		DisplayedChatScrollViewDataList.Clear();
		ChatMultiTemplateComponent?.RefreshByData(DisplayedChatScrollViewDataList);
	}

	private void AddAllMessageTasks()
	{
		if (DisplayData != null)
		{
			for (int i = DisplayData.ReadIndex + 1; i < DisplayData.ChatDataList.Count; i++)
			{
				AddShowMessageTask(i);
			}
			bool flag = !DisplayData.IsLastOption();
			if (flag)
			{
				AddEndLineTask();
			}
			AddUpdateProgressTask(DisplayData);
			if (flag)
			{
				AddExecuteEndCallBackTask();
			}
		}
	}

	private void AddShowMessageTask(int chatIndex)
	{
		if (DisplayData == null)
		{
			return;
		}
		PhoneMsgChatData phoneMsgChatData = DisplayData.ChatDataList[chatIndex];
		EPhoneMsgContentType chatContentType = phoneMsgChatData.ChatContentType;
		AddRefreshReadIndexTask(chatIndex);
		if (chatContentType == EPhoneMsgContentType.Tips && (phoneMsgChatData.ContentType == EChatMsgType.Task || phoneMsgChatData.ContentType == EChatMsgType.Activity || phoneMsgChatData.ContentType == EChatMsgType.ActivityMainView || phoneMsgChatData.ContentType == EChatMsgType.ActivityMainViewByController))
		{
			AddUpdateProgressTask(DisplayData);
		}
		AddRefreshChatContentTask(chatIndex);
		switch (chatContentType)
		{
		case EPhoneMsgContentType.Other:
			AddShowInputtingAnimationTask(chatIndex);
			AddShowSpeakerContentAnimationTask(chatIndex);
			break;
		case EPhoneMsgContentType.Self:
			AddShowSpeakerContentAnimationTask(chatIndex);
			break;
		case EPhoneMsgContentType.Tips:
			switch (phoneMsgChatData.ContentType)
			{
			case EChatMsgType.Tips:
				AddShowSystemTipsAnimationTask(chatIndex);
				break;
			case EChatMsgType.Task:
				AddShowTaskAnimationTask(chatIndex);
				break;
			case EChatMsgType.Birthday:
				AddShowBirthdayAnimationTask(chatIndex);
				break;
			case EChatMsgType.Reward:
				AddShowRewardAnimationTask(chatIndex);
				break;
			case EChatMsgType.Activity:
			case EChatMsgType.ActivityMainView:
			case EChatMsgType.ActivityMainViewByController:
				AddShowActivityAnimationTask(chatIndex);
				break;
			case EChatMsgType.TextOption:
			case EChatMsgType.EmojiOption:
			case EChatMsgType.Voice:
				break;
			}
			break;
		}
	}

	private void RefreshOtherInfo()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (DisplayData == null)
		{
			return;
		}
		Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(DisplayData.ShortMsgId);
		if (!phoneMsgConfig.HasValue)
		{
			return;
		}
		ShortMessage value = phoneMsgConfig.Value;
		int whichChat = value.WhichChat;
		Nullable chatPartnerConfigNew = PhoneMsgModel.Instance.GetChatPartnerConfigNew(whichChat);
		if (!chatPartnerConfigNew.HasValue)
		{
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		ChatPartner value2 = chatPartnerConfigNew.Value;
		instance.SetLocalTextNew(text, value2.Name);
		value2 = chatPartnerConfigNew.Value;
		bool isGroupChat = value2.IsGroupChat;
		((UUIItem)GetText(1)).SetUIActive(!isGroupChat);
		((UUIItem)GetSprite(19)).SetUIActive(!isGroupChat);
		GetItem(2).SetUIActive(isGroupChat);
		if (isGroupChat)
		{
			UUIText? text2 = GetText(3);
			value2 = chatPartnerConfigNew.Value;
			text2.SetText(value2.PeopleNum.ToString(), true);
		}
		else
		{
			value2 = chatPartnerConfigNew.Value;
			string desc = value2.Desc;
			if (!string.IsNullOrEmpty(desc))
			{
				((UUIItem)GetText(1)).SetUIActive(true);
				LguiUtil.Instance.SetLocalTextNew(GetText(1), desc);
				((UUIItem)GetSprite(19)).SetUIActive(true);
			}
			else
			{
				((UUIItem)GetText(1)).SetUIActive(false);
				((UUIItem)GetSprite(19)).SetUIActive(false);
			}
		}
		RefreshChatBg();
	}

	private IMultiTemplateGridData? CreateChatData(PhoneMsgChatData data)
	{
		switch (data.ChatContentType)
		{
		case EPhoneMsgContentType.Other:
			return new OtherChatGridData(data)
			{
				OnItemClickDelegate = OnChatItemClick
			};
		case EPhoneMsgContentType.Self:
			return new SelfChatGridData(data)
			{
				OnOptionItemClickDelegate = OnOptionItemClick,
				OnItemClickDelegate = OnChatItemClick
			};
		case EPhoneMsgContentType.Tips:
			switch (data.ContentType)
			{
			case EChatMsgType.Tips:
				return new TipsChatGridData(data);
			case EChatMsgType.Task:
				return new TaskChatGridData(data);
			case EChatMsgType.Birthday:
				return new BirthdayChatGridData(data);
			case EChatMsgType.Reward:
				return new RewardChatGridData(data)
				{
					OnRewardClick = OnRewardClick
				};
			case EChatMsgType.Activity:
			case EChatMsgType.ActivityMainView:
			case EChatMsgType.ActivityMainViewByController:
				return new ActivityChatGridData(data);
			default:
				return null;
			}
		default:
			return null;
		}
	}

	private void OnRewardClick()
	{
		AddReceiveRewardTask();
	}

	private void ShowReadChatContents()
	{
		if (ChatMultiTemplateComponent != null)
		{
			ChatMultiTemplateComponent.RefreshByData(DisplayedChatScrollViewDataList);
			NeedScrollToEndOnLateTick = true;
		}
	}

	private void ScrollToChatItem(int index, bool bTween = true)
	{
		if (ChatMultiTemplateComponent == null)
		{
			return;
		}
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(4);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem itemByDisplayIndex = ChatMultiTemplateComponent.GetItemByDisplayIndex(index);
			if (itemByDisplayIndex != null)
			{
				scrollViewWithScrollbar.ScrollTo(itemByDisplayIndex, bTween);
			}
		}
	}

	private void AddRefreshReadIndexTask(int chatIndex)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("ChatPerformance", () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return RefreshReadIndexAsync(chatIndex);
		});
		RunAsyncTask(task);
	}

	private UniTask RefreshReadIndexAsync(int chatIndex)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		ShortMessageDisplayData displayData = DisplayData;
		if (displayData.ReadIndex >= displayData.ChatDataList.Count - 1)
		{
			displayData.ReadIndex = displayData.ChatDataList.Count - 1;
			return UniTask.CompletedTask;
		}
		displayData.ReadIndex = chatIndex;
		return UniTask.CompletedTask;
	}

	private void AddRefreshChatContentTask(int chatIndex)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("ChatPerformance", () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return RefreshChatContentAsync(chatIndex);
		});
		RunAsyncTask(task);
	}

	private UniTask RefreshChatContentAsync(int chatIndex)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		ShortMessageDisplayData displayData = DisplayData;
		if (chatIndex > displayData.ChatDataList.Count - 1)
		{
			return UniTask.CompletedTask;
		}
		IMultiTemplateGridData multiTemplateGridData = CreateChatData(displayData.ChatDataList[chatIndex]);
		if (multiTemplateGridData == null)
		{
			return UniTask.CompletedTask;
		}
		DisplayedChatScrollViewDataList.Add(multiTemplateGridData);
		ChatMultiTemplateComponent.AddItem(multiTemplateGridData);
		return UniTask.CompletedTask;
	}

	private void AddShowInputtingAnimationTask(int chatIndex)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = null;
		task = new UiAsyncTask("ChatPerformance", () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return ShowInputtingAnimationAsync(chatIndex);
		}, () =>
		{
			if (task != null)
			{
				OnShowInputtingAnimationCanceled(task.Status, chatIndex);
			}
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CShowInputtingAnimationAsync_003Ed__68))]
	private UniTask ShowInputtingAnimationAsync(int chatIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowInputtingAnimationAsync_003Ed__68 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.chatIndex = chatIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowInputtingAnimationAsync_003Ed__68>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnShowInputtingAnimationCanceled(EUiAsyncTaskStatus status, int chatIndex)
	{
		IsInInputtingAnimation = false;
		InputtingAnimationChatIndex = -1;
		if (status == EUiAsyncTaskStatus.Running && ChatMultiTemplateComponent.GetTemplateIndexByDisplayIndex(chatIndex) == 0)
		{
			if (ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatIndex) is PhoneMsgOtherChatItem phoneMsgOtherChatItem)
			{
				phoneMsgOtherChatItem.StopInputtingAnimation();
			}
			StopScrollTweenAnimation();
		}
	}

	private void AddShowSpeakerContentAnimationTask(int chatIndex)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = null;
		task = new UiAsyncTask("ChatPerformance", () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return ShowSpeakerContentAnimationAsync(chatIndex);
		}, () =>
		{
			if (task != null)
			{
				OnShowSpeakerContentAnimationCanceled(task.Status, chatIndex);
			}
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CShowSpeakerContentAnimationAsync_003Ed__71))]
	private UniTask ShowSpeakerContentAnimationAsync(int chatIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowSpeakerContentAnimationAsync_003Ed__71 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.chatIndex = chatIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowSpeakerContentAnimationAsync_003Ed__71>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnShowSpeakerContentAnimationCanceled(EUiAsyncTaskStatus status, int chatIndex)
	{
		if (status != EUiAsyncTaskStatus.Running)
		{
			return;
		}
		EChatTemplateType templateIndexByDisplayIndex = (EChatTemplateType)ChatMultiTemplateComponent.GetTemplateIndexByDisplayIndex(chatIndex);
		if (templateIndexByDisplayIndex == EChatTemplateType.Other || templateIndexByDisplayIndex == EChatTemplateType.Self)
		{
			if (ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatIndex) is PhoneMsgOtherChatItem phoneMsgOtherChatItem)
			{
				phoneMsgOtherChatItem.StopChatContentAnimation();
			}
			StopScrollTweenAnimation();
		}
	}

	private void AddShowSystemTipsAnimationTask(int chatIndex)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = null;
		task = new UiAsyncTask("ChatPerformance", () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return ShowSystemTipsAnimationAsync(chatIndex);
		}, () =>
		{
			if (task != null)
			{
				OnShowSystemTipsAnimationCanceled(task.Status, chatIndex);
			}
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CShowSystemTipsAnimationAsync_003Ed__74))]
	private UniTask ShowSystemTipsAnimationAsync(int chatIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowSystemTipsAnimationAsync_003Ed__74 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.chatIndex = chatIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowSystemTipsAnimationAsync_003Ed__74>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnShowSystemTipsAnimationCanceled(EUiAsyncTaskStatus status, int chatIndex)
	{
		if (status == EUiAsyncTaskStatus.Running && ChatMultiTemplateComponent.GetTemplateIndexByDisplayIndex(chatIndex) == 2)
		{
			if (ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatIndex) is TipsChatItem tipsChatItem)
			{
				tipsChatItem.StopTipsAnimation();
			}
			StopScrollTweenAnimation();
		}
	}

	private void AddShowRewardAnimationTask(int chatIndex)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = null;
		task = new UiAsyncTask("ChatPerformance", () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return ShowRewardAnimationAsync(chatIndex);
		}, () =>
		{
			if (task != null)
			{
				OnShowRewardAnimationCanceled(task.Status, chatIndex);
			}
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CShowRewardAnimationAsync_003Ed__77))]
	private UniTask ShowRewardAnimationAsync(int chatIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowRewardAnimationAsync_003Ed__77 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.chatIndex = chatIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowRewardAnimationAsync_003Ed__77>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnShowRewardAnimationCanceled(EUiAsyncTaskStatus status, int chatIndex)
	{
		if (status == EUiAsyncTaskStatus.Running && ChatMultiTemplateComponent.GetTemplateIndexByDisplayIndex(chatIndex) == 5)
		{
			if (ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatIndex) is RewardChatItem rewardChatItem)
			{
				rewardChatItem.StopRewardAnimation();
			}
			StopScrollTweenAnimation();
		}
	}

	private void AddShowBirthdayAnimationTask(int chatIndex)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = null;
		task = new UiAsyncTask("ChatPerformance", () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return ShowBirthdayAnimationAsync(chatIndex);
		}, () =>
		{
			if (task != null)
			{
				OnShowBirthdayAnimationCanceled(task.Status, chatIndex);
			}
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CShowBirthdayAnimationAsync_003Ed__80))]
	private UniTask ShowBirthdayAnimationAsync(int chatIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowBirthdayAnimationAsync_003Ed__80 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.chatIndex = chatIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowBirthdayAnimationAsync_003Ed__80>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnShowBirthdayAnimationCanceled(EUiAsyncTaskStatus status, int chatIndex)
	{
		if (status == EUiAsyncTaskStatus.Running && ChatMultiTemplateComponent.GetTemplateIndexByDisplayIndex(chatIndex) == 4)
		{
			if (ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatIndex) is BirthdayChatItem birthdayChatItem)
			{
				birthdayChatItem.StopBirthdayAnimation();
			}
			StopScrollTweenAnimation();
		}
	}

	private void AddShowTaskAnimationTask(int chatIndex)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = null;
		task = new UiAsyncTask("ChatPerformance", () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return ShowTaskAnimationAsync(chatIndex);
		}, () =>
		{
			if (task != null)
			{
				OnShowTaskAnimationCanceled(task.Status, chatIndex);
			}
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CShowTaskAnimationAsync_003Ed__83))]
	private UniTask ShowTaskAnimationAsync(int chatIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowTaskAnimationAsync_003Ed__83 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.chatIndex = chatIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowTaskAnimationAsync_003Ed__83>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnShowTaskAnimationCanceled(EUiAsyncTaskStatus status, int chatIndex)
	{
		if (status == EUiAsyncTaskStatus.Running && ChatMultiTemplateComponent.GetTemplateIndexByDisplayIndex(chatIndex) == 3)
		{
			if (ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatIndex) is TaskChatItem taskChatItem)
			{
				taskChatItem.StopTaskAnimation();
			}
			StopScrollTweenAnimation();
		}
	}

	private void AddShowActivityAnimationTask(int chatIndex)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = null;
		task = new UiAsyncTask("ChatPerformance", () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return ShowActivityAnimationAsync(chatIndex);
		}, () =>
		{
			if (task != null)
			{
				OnShowActivityAnimationCanceled(task.Status, chatIndex);
			}
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CShowActivityAnimationAsync_003Ed__86))]
	private UniTask ShowActivityAnimationAsync(int chatIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowActivityAnimationAsync_003Ed__86 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.chatIndex = chatIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowActivityAnimationAsync_003Ed__86>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnShowActivityAnimationCanceled(EUiAsyncTaskStatus status, int chatIndex)
	{
		if (status == EUiAsyncTaskStatus.Running && ChatMultiTemplateComponent.GetTemplateIndexByDisplayIndex(chatIndex) == 7)
		{
			if (ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatIndex) is ActivityChatItem activityChatItem)
			{
				activityChatItem.StopActivityAnimation();
			}
			StopScrollTweenAnimation();
		}
	}

	private void AddEndLineTask()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = null;
		task = new UiAsyncTask("ChatPerformance", ShowEndLineAsync, () =>
		{
			if (task != null)
			{
				OnEndLineCanceled(task.Status);
			}
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CShowEndLineAsync_003Ed__89))]
	private UniTask ShowEndLineAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowEndLineAsync_003Ed__89 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowEndLineAsync_003Ed__89>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnEndLineCanceled(EUiAsyncTaskStatus status)
	{
		if (status == EUiAsyncTaskStatus.Running)
		{
			StopScrollTweenAnimation();
		}
	}

	private void AddMaskEnableTask()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("ChatPerformance", MaskEnableAsync, () =>
		{
			OnMaskEnableCanceled(EUiAsyncTaskStatus.Running);
		});
		RunAsyncTask(task);
	}

	private UniTask MaskEnableAsync()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(4);
		if (scrollViewWithScrollbar != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetCanScroll(false);
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = GetScrollViewWithScrollbar(4);
		if (scrollViewWithScrollbar2 != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar2).SetRayCastTargetForScrollView(false);
		}
		IsPlaying = true;
		UUIItem? item = GetItem(16);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		return UniTask.CompletedTask;
	}

	private void OnMaskEnableCanceled(EUiAsyncTaskStatus status)
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(4);
		if (scrollViewWithScrollbar != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetCanScroll(true);
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = GetScrollViewWithScrollbar(4);
		if (scrollViewWithScrollbar2 != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar2).SetRayCastTargetForScrollView(true);
		}
		IsPlaying = false;
	}

	private void AddMaskDisableTask()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("ChatPerformance", MaskDisableAsync, () =>
		{
			OnMaskDisableCanceled(EUiAsyncTaskStatus.Running);
		});
		RunAsyncTask(task);
	}

	private UniTask MaskDisableAsync()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(4);
		if (scrollViewWithScrollbar != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetCanScroll(true);
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = GetScrollViewWithScrollbar(4);
		if (scrollViewWithScrollbar2 != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar2).SetRayCastTargetForScrollView(true);
		}
		IsPlaying = false;
		CheckNaviBtnBlankShow();
		return UniTask.CompletedTask;
	}

	private void OnMaskDisableCanceled(EUiAsyncTaskStatus status)
	{
		if (status == EUiAsyncTaskStatus.Running)
		{
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(4);
			if (scrollViewWithScrollbar != null)
			{
				((UUIScrollViewComponent)scrollViewWithScrollbar).SetCanScroll(true);
			}
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = GetScrollViewWithScrollbar(4);
			if (scrollViewWithScrollbar2 != null)
			{
				((UUIScrollViewComponent)scrollViewWithScrollbar2).SetRayCastTargetForScrollView(true);
			}
			IsPlaying = false;
		}
	}

	private void AddUpdateProgressTask(ShortMessageDisplayData displayData)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("ChatPerformance", () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return UpdateProgressAsync(displayData);
		});
		RunAsyncTask(task);
	}

	private UniTask UpdateProgressAsync(ShortMessageDisplayData displayData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return UpdateProgressToServerAsync(displayData);
	}

	[AsyncStateMachine(typeof(_003CUpdateProgressToServerAsync_003Ed__99))]
	private UniTask UpdateProgressToServerAsync(ShortMessageDisplayData displayData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateProgressToServerAsync_003Ed__99 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.displayData = displayData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateProgressToServerAsync_003Ed__99>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void AddExecuteEndCallBackTask()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("ChatPerformance", ExecuteEndCallBackAsync);
		RunAsyncTask(task);
	}

	private UniTask ExecuteEndCallBackAsync()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (DisplayData != null)
		{
			OnMsgReadFinished?.Invoke(DisplayData.ShortMsgId);
			CheckNaviBtnBlankShow();
		}
		return UniTask.CompletedTask;
	}

	private void AddSelectOptionTask(int chatItemIndex, int selectedIndex)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass102_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass102_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.chatItemIndex = chatItemIndex;
		CS_0024_003C_003E8__locals4.selectedIndex = selectedIndex;
		UiAsyncTask task = new UiAsyncTask("ChatPerformance", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass102_0._003C_003CAddSelectOptionTask_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass102_0._003C_003CAddSelectOptionTask_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass102_0._003C_003CAddSelectOptionTask_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CSelectOptionAsync_003Ed__103))]
	private UniTask SelectOptionAsync(int chatItemIndex, int selectedIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectOptionAsync_003Ed__103 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.chatItemIndex = chatItemIndex;
		obj.selectedIndex = selectedIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectOptionAsync_003Ed__103>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void AddAnswerItemHideOptionTask(int chatItemIndex)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = null;
		task = new UiAsyncTask("ChatPerformance", () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return AnswerItemHideOptionAsync(chatItemIndex);
		}, () =>
		{
			if (task != null)
			{
				OnAnswerItemHideOptionCanceled(task.Status, chatItemIndex);
			}
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CAnswerItemHideOptionAsync_003Ed__105))]
	private UniTask AnswerItemHideOptionAsync(int chatItemIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAnswerItemHideOptionAsync_003Ed__105 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.chatItemIndex = chatItemIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAnswerItemHideOptionAsync_003Ed__105>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnAnswerItemHideOptionCanceled(EUiAsyncTaskStatus status, int chatItemIndex)
	{
		if (status == EUiAsyncTaskStatus.Running)
		{
			if (ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatItemIndex) is PhoneMsgSelfChatItem phoneMsgSelfChatItem)
			{
				phoneMsgSelfChatItem.StopOptionHideAnimation();
			}
			NeedCheckAdapt = false;
			UUIVerticalLayout? verticalLayout = GetVerticalLayout(5);
			if (verticalLayout != null)
			{
				verticalLayout.SetHeightFitToChildren(true);
			}
		}
	}

	private void AddAnswerItemShowChatContentTask(int chatItemIndex)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = null;
		task = new UiAsyncTask("ChatPerformance", () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return AnswerItemShowChatContentAsync(chatItemIndex);
		}, () =>
		{
			if (task != null)
			{
				OnAnswerItemShowChatContentCanceled(task.Status, chatItemIndex);
			}
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CAnswerItemShowChatContentAsync_003Ed__108))]
	private UniTask AnswerItemShowChatContentAsync(int chatItemIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAnswerItemShowChatContentAsync_003Ed__108 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.chatItemIndex = chatItemIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAnswerItemShowChatContentAsync_003Ed__108>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnAnswerItemShowChatContentCanceled(EUiAsyncTaskStatus status, int chatItemIndex)
	{
		if (status == EUiAsyncTaskStatus.Running && ChatMultiTemplateComponent.GetProxyByDisplayIndex(chatItemIndex) is PhoneMsgSelfChatItem phoneMsgSelfChatItem)
		{
			phoneMsgSelfChatItem.StopChatContentAnimation(afterAnswer: true);
		}
	}

	private void AddAfterAnswerTask(int chatItemIndex)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = null;
		task = new UiAsyncTask("ChatPerformance", () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return AfterAnswerAsync(chatItemIndex);
		}, () =>
		{
			if (task != null)
			{
				OnAfterAnswerCanceled(task.Status, chatItemIndex);
			}
		});
		RunAsyncTask(task);
	}

	private UniTask AfterAnswerAsync(int chatItemIndex)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		AddAnswerItemHideOptionTask(chatItemIndex);
		AddAnswerItemShowChatContentTask(chatItemIndex);
		AddAllMessageTasks();
		AddMaskDisableTask();
		return UniTask.CompletedTask;
	}

	private void OnAfterAnswerCanceled(EUiAsyncTaskStatus status, int chatItemIndex)
	{
		if (status == EUiAsyncTaskStatus.Running)
		{
			CancelAllAsyncTask();
		}
	}

	private void AddReceiveRewardTask()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("ChatPerformance", ReceiveRewardAsync);
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CReceiveRewardAsync_003Ed__114))]
	private UniTask ReceiveRewardAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CReceiveRewardAsync_003Ed__114 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReceiveRewardAsync_003Ed__114>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayScrollTweenAnimationAsync_003Ed__115))]
	private UniTask PlayScrollTweenAnimationAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayScrollTweenAnimationAsync_003Ed__115 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayScrollTweenAnimationAsync_003Ed__115>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SkipPlayScrollTweenAnimation()
	{
		StopScrollTweenAnimation();
		ScrollToChatItem(DisplayedChatScrollViewDataList.Count - 1, bTween: false);
		if (ScrollTweenCustomPromise != null)
		{
			ScrollTweenCustomPromise.SetResult(true);
		}
		if (ScrollTweenHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(ScrollTweenHandle);
		}
		ScrollTweenHandle = null;
	}

	private void StopScrollTweenAnimation()
	{
		NeedScrollTween = false;
		NeedScrollOnNextTick = false;
		((UUIScrollViewComponent)GetScrollViewWithScrollbar(4)).StopMovement();
	}

	private void OnOptionItemClick(int chatItemIndex, int selectedIndex)
	{
		if (!IsPlaying && DisplayData.ChatDataList[chatItemIndex] != null)
		{
			AddMaskEnableTask();
			AddSelectOptionTask(chatItemIndex, selectedIndex);
			AddAfterAnswerTask(chatItemIndex);
		}
	}

	public void LogReport(int shortMessageId, int viewType)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		PhoneMsgConfig instance = PhoneMsgConfig.Instance;
		PhoneMsgModel instance2 = PhoneMsgModel.Instance;
		Nullable phoneMsgConfig = instance.GetPhoneMsgConfig(shortMessageId);
		if (!phoneMsgConfig.HasValue)
		{
			return;
		}
		ShortMessage value = phoneMsgConfig.Value;
		int whichChat = value.WhichChat;
		Nullable chatPartnerConfigNew = instance2.GetChatPartnerConfigNew(whichChat);
		PhoneMsgShortMsgData phoneMsgShortMsgDataByShortMsgId = instance2.GetPhoneMsgShortMsgDataByShortMsgId(shortMessageId);
		if (phoneMsgShortMsgDataByShortMsgId == null)
		{
			return;
		}
		OnSelectShortMessageLogEvent onSelectShortMessageLogEvent = new OnSelectShortMessageLogEvent();
		onSelectShortMessageLogEvent.i_id = shortMessageId;
		int i_type;
		if (chatPartnerConfigNew.HasValue)
		{
			ChatPartner value2 = chatPartnerConfigNew.Value;
			if (value2.IsGroupChat)
			{
				i_type = 1;
				goto IL_0073;
			}
		}
		i_type = 2;
		goto IL_0073;
		IL_0073:
		onSelectShortMessageLogEvent.i_type = i_type;
		onSelectShortMessageLogEvent.i_reason = viewType;
		onSelectShortMessageLogEvent.l_received_time = (int)phoneMsgShortMsgDataByShortMsgId.UnLockTime;
		value = phoneMsgConfig.Value;
		onSelectShortMessageLogEvent.i_role_id = value.WhichChat;
		LogReportController.Instance.LogReport(onSelectShortMessageLogEvent);
	}

	private void OnChatItemClick(int chatItemIndex)
	{
		PhoneMsgChatData phoneMsgChatData = DisplayData.ChatDataList[chatItemIndex];
		if (phoneMsgChatData != null && phoneMsgChatData.ContentType == EChatMsgType.Voice)
		{
			OnVoiceChatItemClick(chatItemIndex);
		}
	}

	private void SetPlayerState(EFavorPlayerStatus playerStatus)
	{
		CurPlayerStatus = playerStatus;
	}

	private void PlayVoice(int index)
	{
		if (!IsPlaying)
		{
			NeedScrollOnNextTick = true;
			NeedScrollToIndex = index;
			NeedScrollTween = true;
		}
		PhoneMsgChatData phoneMsgChatData = DisplayData.ChatDataList[index];
		VoiceAudioComp?.StopAudio();
		VoiceAudioComp?.TryPlayPhoneMessageVoice(phoneMsgChatData.TalkItem);
		SetPlayerState(EFavorPlayerStatus.Play);
		CurPlayingVoiceItemIndex = index;
	}

	private void StopVoice()
	{
		VoiceAudioComp?.StopAudio();
		ResetVoicePlaying();
	}

	private EFavorPlayerStatus PlayOrStopVoiceByIndex(int index)
	{
		if (CurPlayerStatus == EFavorPlayerStatus.Play && CurPlayingVoiceItemIndex == index)
		{
			return EFavorPlayerStatus.Stop;
		}
		return EFavorPlayerStatus.Play;
	}

	private void OnVoiceAudioStart()
	{
		SetPlayerState(EFavorPlayerStatus.Play);
	}

	private void OnVoiceAudioEnd()
	{
		if (!TryJumpToNextUnPlayedVoiceItem())
		{
			ResetVoicePlaying();
		}
	}

	private void OnVoiceAudioLoadTimeout()
	{
		ResetVoicePlaying();
	}

	private void OnVoiceChatItemClick(int itemIndex)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		if (VoiceAudioComp == null)
		{
			return;
		}
		PhoneMsgChatData phoneMsgChatData = DisplayData.ChatDataList[itemIndex];
		IsNeedJump = !phoneMsgChatData.IsVoicePlayed;
		ISyncGridProxy proxyByDisplayIndex = ChatMultiTemplateComponent.GetProxyByDisplayIndex(itemIndex);
		IPhoneMsgChatItem phoneMsgChatItem;
		switch (phoneMsgChatData.ChatContentType)
		{
		case EPhoneMsgContentType.Self:
			phoneMsgChatItem = proxyByDisplayIndex as PhoneMsgSelfChatItem;
			break;
		case EPhoneMsgContentType.Other:
			phoneMsgChatItem = proxyByDisplayIndex as PhoneMsgOtherChatItem;
			break;
		default:
			return;
		}
		EFavorPlayerStatus eFavorPlayerStatus = PlayOrStopVoiceByIndex(itemIndex);
		if (phoneMsgChatItem == null)
		{
			return;
		}
		switch (eFavorPlayerStatus)
		{
		case EFavorPlayerStatus.Play:
			if (CurPlayingVoiceItemIndex >= 0)
			{
				StopVoice();
			}
			CurPlayingChatItemProxy = phoneMsgChatItem;
			CurPlayingChatItemProxy.ShowVoiceTextPanel(() =>
			{
				if (!IsPlaying)
				{
					NeedScrollOnNextTick = true;
					NeedScrollToIndex = itemIndex;
					NeedScrollTween = true;
				}
			});
			CurPlayingChatItemProxy.PlayVoicePlayingAnimationAsync();
			PhoneMsgModel.Instance.AddVoiceRedDot(phoneMsgChatData.VoiceEventHash);
			PlayVoice(itemIndex);
			break;
		case EFavorPlayerStatus.Stop:
			StopVoice();
			break;
		}
	}

	private bool TryJumpToNextUnPlayedVoiceItem()
	{
		if (!IsNeedJump)
		{
			return false;
		}
		if (CurPlayingVoiceItemIndex >= 0 && DisplayData != null)
		{
			int count = DisplayData.ChatDataList.Count;
			for (int i = CurPlayingVoiceItemIndex + 1; i < count; i++)
			{
				PhoneMsgChatData phoneMsgChatData = DisplayData.ChatDataList[i];
				if (phoneMsgChatData != null && phoneMsgChatData.ContentType == EChatMsgType.Voice && !phoneMsgChatData.IsVoicePlayed)
				{
					IsNeedJump = false;
					OnVoiceChatItemClick(i);
					return true;
				}
			}
		}
		return false;
	}

	private void OnScrollViewPointerUp(ULGUIPointerEventData? eventData)
	{
		if (eventData != null && eventData.dragComponent == null && CurPlayerStatus == EFavorPlayerStatus.Play && IsPlaying)
		{
			IsNeedJump = true;
			if (!TryJumpToNextUnPlayedVoiceItem())
			{
				ResetVoicePlaying();
			}
		}
	}

	private void ResetVoicePlaying()
	{
		SetPlayerState(EFavorPlayerStatus.Stop);
		CurPlayingChatItemProxy?.SkipVoicePlayingAnimation();
		CurPlayingVoiceItemIndex = -1;
		CurPlayingChatItemProxy = null;
	}
}
