using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Module.UiNavigation.UIComponent;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Ui.PhoneMessage.View;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhoneMsgPanelViewBig(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		ItemCaption,
		PanelNull,
		TabScroll,
		Content,
		ChatPartnerTabItem,
		BtnSet,
		PanelPhoneSystemChatPanel,
		Null,
		SettingBtnRedDotItem,
		ItemFilter,
		PartnerEmpty,
		TexPanelL,
		TexModelT,
		TexSkinEmptyBg,
		SprBg,
		TxtTitle,
		PnlContentSkinL,
		PnlContentSkinTitle,
		PnlContentSkinEmptyR,
		TexSkinR,
		TexSkinRTopicShow,
		PnlPetContent
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAndRefreshChatPartnerTab_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgPanelViewBig _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgPanelViewBig phoneMsgPanelViewBig = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					phoneMsgPanelViewBig.ChatPartnerTabScroll = new PhoneSystemChatPartnerTabScroll(phoneMsgPanelViewBig.GetMultiTemplateScrollViewComponent(2));
					phoneMsgPanelViewBig.ChatPartnerTabScroll.SetOnPartnerClick(phoneMsgPanelViewBig.HandleSelectGridProxy);
					phoneMsgPanelViewBig.ChatPartnerTabScroll.SetOnChatItemClick(phoneMsgPanelViewBig.OnSelectUpdateChatPanel);
					phoneMsgPanelViewBig.ChatPartnerTabScroll.RefreshByData(phoneMsgPanelViewBig.ChatPartnerTabItemDataList);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAndRefreshChatPartnerTab_003Ed__40>(ref val, ref this);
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
	private struct _003CCreateCharmAndPlayAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgPanelViewBig _003C_003E4__this;

		public string spinepre;

		public UUIItem petItem;

		public int charmId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgPanelViewBig CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = CS_0024_003C_003E8__locals4.CharmPanel.CreateThenShowByPathAsync(spinepre, petItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCharmAndPlayAsync_003Ed__30>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals4.CharmPanel.Play(charmId);
				HotKeyComponentUtil.SetupComponents(CS_0024_003C_003E8__locals4.RootItem, EHotKeyCacheKey.PhonePetInteractCallback, (PhonePetInteractComponent component) =>
				{
					component.SetDataCallback(() =>
					{
						CS_0024_003C_003E8__locals4.CharmPanel.TriggerInteract();
						return 0;
					});
				});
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
	private struct _003CCreateRightEmptyAndPlayAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgPanelViewBig _003C_003E4__this;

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
			PhoneMsgPanelViewBig phoneMsgPanelViewBig = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phoneMsgPanelViewBig.rightemptypre.CreateThenShowByPathAsync(prefabPath, parentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRightEmptyAndPlayAsync_003Ed__33>(ref val2, ref this);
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
				UUIItem rootItem = phoneMsgPanelViewBig.rightemptypre.GetRootItem();
				if (rootItem != null && ((UnrealObject)rootItem).IsValid())
				{
					phoneMsgPanelViewBig.rightEmptySeqPlayer?.Clear();
					phoneMsgPanelViewBig.rightEmptySeqPlayer = new LevelSequencePlayer(rootItem);
					phoneMsgPanelViewBig.rightEmptySeqPlayer.PlayLevelSequenceByName("Idle");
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
	private struct _003CCreateTitle1AndPlayAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgPanelViewBig _003C_003E4__this;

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
			PhoneMsgPanelViewBig phoneMsgPanelViewBig = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phoneMsgPanelViewBig.title1pre.CreateThenShowByPathAsync(prefabPath, parentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTitle1AndPlayAsync_003Ed__32>(ref val2, ref this);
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
				UUIItem rootItem = phoneMsgPanelViewBig.title1pre.GetRootItem();
				if (rootItem != null && ((UnrealObject)rootItem).IsValid())
				{
					phoneMsgPanelViewBig.title1SeqPlayer?.Clear();
					phoneMsgPanelViewBig.title1SeqPlayer = new LevelSequencePlayer(rootItem);
					phoneMsgPanelViewBig.title1SeqPlayer.PlayLevelSequenceByName("Idle");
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
	private struct _003COnBeforeStartAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgPanelViewBig _003C_003E4__this;

		private int _003CautoOpenShortMsgId_003E5__2;

		private int _003CpartnerId_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_037c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0381: Unknown result type (might be due to invalid IL or missing references)
			//IL_0389: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0402: Unknown result type (might be due to invalid IL or missing references)
			//IL_040a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			//IL_033e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_0347: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0361: Unknown result type (might be due to invalid IL or missing references)
			//IL_0363: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgPanelViewBig phoneMsgPanelViewBig = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (PhoneMsgModel.Instance.IsPhoneChatShowInitDone)
					{
						EventSystem.Instance.Emit(EEventName.OnPhoneMsgPanelOpen);
						PhoneMsgModel.Instance.SetLastOpenBigPanelTime(TimeUtil.Instance.GetServerTimeStamp());
						phoneMsgPanelViewBig.CaptionItem = new PopupCaptionItem();
						phoneMsgPanelViewBig.ChatPanel = new PhoneSystemChatPanel();
						phoneMsgPanelViewBig.FilterPanel = new PhoneViewFilterEntry();
						phoneMsgPanelViewBig.SeqPlayer = new LevelSequencePlayer(phoneMsgPanelViewBig.RootItem);
						UniTask[] array = new UniTask[3]
						{
							phoneMsgPanelViewBig.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)phoneMsgPanelViewBig.GetItem(0)).GetOwner()),
							phoneMsgPanelViewBig.ChatPanel.CreateThenShowByActorAsync(((UActorComponent)phoneMsgPanelViewBig.GetItem(6)).GetOwner()),
							phoneMsgPanelViewBig.FilterPanel.CreateThenShowByActorAsync(((UActorComponent)phoneMsgPanelViewBig.GetItem(9)).GetOwner())
						};
						phoneMsgPanelViewBig.ChatPanel.SetIsBigView(isbig: true);
						val2 = UniTask.WhenAll(array);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_0180;
					}
					Log.Instance.Error((ELogModule)316, (ELogAuthor)44, "聊天气泡&背景未初始化完成，不能打开手机通讯大界面。", default(ReadOnlySpan<(string, object)>));
					phoneMsgPanelViewBig.CloseMe();
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0180;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0246;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0398;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0398:
					val.GetResult();
					goto IL_039f;
					IL_0246:
					val.GetResult();
					phoneMsgPanelViewBig.GetItem(10).SetUIActive(phoneMsgPanelViewBig.ChatPartnerTabItemDataList.Count == 0);
					if (!(phoneMsgPanelViewBig.OpenParam is PhoneMsgPanelViewData phoneMsgPanelViewData))
					{
						Log.Instance.Warn((ELogModule)316, (ELogAuthor)44, "打开手机界面PhoneMsgPanelViewBig时OpenParam未定义，埋点上报不生效！", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						phoneMsgPanelViewBig.LogReportOpenPhoneView(phoneMsgPanelViewData.OpenWay, phoneMsgPanelViewData.ViewType);
						_003CautoOpenShortMsgId_003E5__2 = 0;
						ShortMessage value;
						if (phoneMsgPanelViewData.ShortMessage.HasValue)
						{
							value = phoneMsgPanelViewData.ShortMessage.Value;
							_003CautoOpenShortMsgId_003E5__2 = value.Id;
						}
						if (_003CautoOpenShortMsgId_003E5__2 != 0)
						{
							Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(_003CautoOpenShortMsgId_003E5__2);
							if (phoneMsgConfig.HasValue)
							{
								value = phoneMsgConfig.Value;
								_003CpartnerId_003E5__3 = value.WhichChat;
								phoneMsgPanelViewBig.SelectAndScrollToChatPartner(_003CpartnerId_003E5__3);
								if (phoneMsgPanelViewBig.ChatPartnerTabScroll != null)
								{
									val2 = phoneMsgPanelViewBig.ChatPartnerTabScroll.EnsureChildBuiltForPartnerAsync(_003CpartnerId_003E5__3);
									val = val2.GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 2);
										_003C_003Eu__1 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
										return;
									}
									goto IL_0398;
								}
								goto IL_039f;
							}
						}
					}
					goto end_IL_000e;
					IL_039f:
					EventSystem.Instance.Emit(EEventName.OnPhoneMsgChatTabClick, _003CautoOpenShortMsgId_003E5__2, _003CpartnerId_003E5__3);
					val2 = phoneMsgPanelViewBig.UpdateChatPanel(_003CautoOpenShortMsgId_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
						return;
					}
					break;
					IL_0180:
					val.GetResult();
					phoneMsgPanelViewBig.CaptionItem.SetCloseCallBack(phoneMsgPanelViewBig.OnClickCloseBtn);
					phoneMsgPanelViewBig.GetItem(1).SetUIActive(true);
					phoneMsgPanelViewBig.ChatPanel.SetUiActive(visibility: false);
					phoneMsgPanelViewBig.ChatPanel.OnAfterOneMsgShow = phoneMsgPanelViewBig.RefreshCurSelectChatTabTextShow;
					phoneMsgPanelViewBig.Proxy = new PhoneSystemChatProxy();
					phoneMsgPanelViewBig.Proxy.RegisterView(phoneMsgPanelViewBig);
					phoneMsgPanelViewBig.InitChatPartnerTabDataList();
					val2 = phoneMsgPanelViewBig.CreateAndRefreshChatPartnerTab();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_0246;
				}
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
	private struct _003CRefreshTabsAndReselectAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgPanelViewBig _003C_003E4__this;

		private int _003CpartnerId_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgPanelViewBig phoneMsgPanelViewBig = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010a;
				}
				phoneMsgPanelViewBig.ChatPartnerTabScroll.RefreshByData(phoneMsgPanelViewBig.ChatPartnerTabItemDataList);
				if (phoneMsgPanelViewBig.RootItem != null && ((UnrealObject)phoneMsgPanelViewBig.RootItem).IsValid() && PhoneMsgModel.Instance.SelectedFilterIdSet.Count == 0 && phoneMsgPanelViewBig.CurrentShowShortMessageId != 0)
				{
					Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(phoneMsgPanelViewBig.CurrentShowShortMessageId);
					if (phoneMsgConfig.HasValue)
					{
						ShortMessage value = phoneMsgConfig.Value;
						_003CpartnerId_003E5__2 = value.WhichChat;
						phoneMsgPanelViewBig.SelectAndScrollToChatPartner(_003CpartnerId_003E5__2);
						if (phoneMsgPanelViewBig.ChatPartnerTabScroll != null)
						{
							UniTask val2 = phoneMsgPanelViewBig.ChatPartnerTabScroll.EnsureChildBuiltForPartnerAsync(_003CpartnerId_003E5__2);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabsAndReselectAsync_003Ed__36>(ref val, ref this);
								return;
							}
							goto IL_010a;
						}
						goto IL_0111;
					}
				}
				goto end_IL_000e;
				IL_0111:
				EventSystem.Instance.Emit(EEventName.OnPhoneMsgChatTabClick, phoneMsgPanelViewBig.CurrentShowShortMessageId, _003CpartnerId_003E5__2);
				goto end_IL_000e;
				IL_010a:
				val.GetResult();
				goto IL_0111;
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
	private struct _003CUpdateChatPanel_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int shortMessageId;

		public PhoneMsgPanelViewBig _003C_003E4__this;

		private Awaiter<ShortMessageDisplayData?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgPanelViewBig phoneMsgPanelViewBig = _003C_003E4__this;
			try
			{
				Awaiter<ShortMessageDisplayData> val;
				if (num != 0)
				{
					val = PhoneMsgModel.Instance.CreateShortMessageDisplayDataByShortMsgId(shortMessageId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ShortMessageDisplayData>, _003CUpdateChatPanel_003Ed__50>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ShortMessageDisplayData result = val.GetResult();
				if (result != null)
				{
					PhoneMsgController.Instance.TopPanelCheckAndPopHead(shortMessageId);
					phoneMsgPanelViewBig.ChatPanel?.RefreshByData(result);
					phoneMsgPanelViewBig.ChatPanel?.SetUiActive(visibility: true);
					if (phoneMsgPanelViewBig.GetItem(1).IsUIActiveSelf())
					{
						phoneMsgPanelViewBig.GetItem(1).SetUIActive(false);
					}
					phoneMsgPanelViewBig.SeqPlayer?.StopSequenceByKey("Null_to_Talk");
					phoneMsgPanelViewBig.SeqPlayer?.PlayLevelSequenceByName("Null_to_Talk");
					phoneMsgPanelViewBig.RefreshTargetChatItemText(shortMessageId);
					phoneMsgPanelViewBig.ChatPanel?.LogReport(shortMessageId, 1);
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

	private int CurrentShowShortMessageId;

	private PopupCaptionItem? CaptionItem;

	private PhoneSystemChatPanel? ChatPanel;

	private TogChatTalkItem? CurSelectTogChatItem;

	private PhoneSystemChatPartnerTabScroll? ChatPartnerTabScroll;

	private List<ChatPartnerTabItemData> ChatPartnerTabItemDataList = new List<ChatPartnerTabItemData>();

	private LevelSequencePlayer? SeqPlayer;

	private LevelSequencePlayer? title1SeqPlayer;

	private LevelSequencePlayer? rightEmptySeqPlayer;

	private PhoneSystemChatProxy Proxy;

	private PhoneViewFilterEntry? FilterPanel;

	private PhoneSystemCharm? CharmPanel;

	private string? charmPrepath = "";

	private UiPanelBase? title1pre;

	private UiPanelBase? leftchatpre;

	private UiPanelBase? rightchatpre;

	private UiPanelBase? rightemptypre;

	private string title1prepath = "";

	private string? leftchatprepath = "";

	private string? rightchatprepath = "";

	private string? rightemptyprepath = "";

	private int CurSelectPartnerId;

	private int LastFocusedPartnerId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIMultiTemplateScrollViewComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUITexture)),
			(12, typeof(UUITexture)),
			(13, typeof(UUITexture)),
			(14, typeof(UUISprite)),
			(15, typeof(UUIText)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUITexture)),
			(20, typeof(UUITexture)),
			(21, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(OnSetClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__24))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		RefreshRedDot();
		RefreshChatShow();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPhoneHaveMsgToRemove, (Action)OnHandleMessagesToDelete);
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
		EventSystem.Instance.Add(EEventName.PhoneMsgDialogBgThemeCharmRedDotUpdate, (Action)RefreshRedDot);
		EventSystem.Instance.Add(EEventName.OnPhoneMsgFilterChanged, (Action)OnFilterChanged);
		EventSystem.Instance.Add(EEventName.OnPhoneMsgChatShowChange, (Action)RefreshChatShow);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPhoneHaveMsgToRemove, (Action)OnHandleMessagesToDelete);
		EventSystem.Instance.Remove(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnInputControllerMainTypeChange));
		EventSystem.Instance.Remove(EEventName.PhoneMsgDialogBgThemeCharmRedDotUpdate, (Action)RefreshRedDot);
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgFilterChanged, (Action)OnFilterChanged);
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgChatShowChange, (Action)RefreshChatShow);
	}

	private void RefreshChatShow()
	{
		RefreshByTheme(PhoneMsgModel.Instance.CurrentUsingChatThemeId);
		SetSpineByCharmId(PhoneMsgModel.Instance.CurrentUsingChatCharmId);
	}

	public void SetSpineByCharmId(int charmId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatCharmConfig = PhoneMsgConfig.Instance.GetChatCharmConfig(charmId);
		if (!chatCharmConfig.HasValue)
		{
			return;
		}
		ChatCharm value = chatCharmConfig.Value;
		string spinepre = value.Spinepre;
		UUIItem item = GetItem(21);
		if (item == null)
		{
			return;
		}
		if (spinepre == "")
		{
			if (item != null)
			{
				item.SetUIActive(false);
			}
			CharmPanel?.SetActive(visibility: false);
			return;
		}
		if (item != null)
		{
			item.SetUIActive(true);
		}
		if (charmPrepath != spinepre)
		{
			CharmPanel?.Destroy();
			CharmPanel = new PhoneSystemCharm();
			charmPrepath = spinepre;
			CreateCharmAndPlayAsync(spinepre, item, charmId);
		}
		else
		{
			CharmPanel?.SetActive(visibility: true);
			CharmPanel?.Play(charmId);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateCharmAndPlayAsync_003Ed__30))]
	private UniTask CreateCharmAndPlayAsync(string spinepre, UUIItem petItem, int charmId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCharmAndPlayAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.spinepre = spinepre;
		obj.petItem = petItem;
		obj.charmId = charmId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCharmAndPlayAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshByTheme(int themeId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatThemeConfig = PhoneMsgConfig.Instance.GetChatThemeConfig(themeId);
		ChatTheme value = chatThemeConfig.Value;
		string bgBlankChat = value.BgBlankChat;
		value = chatThemeConfig.Value;
		string prefabBlankChat = value.PrefabBlankChat;
		UUITexture texture = GetTexture(13);
		UUIItem item = GetItem(18);
		if (texture != null && bgBlankChat != "")
		{
			SetTextureByPath(bgBlankChat, texture);
			rightemptypre?.SetActive(visibility: false);
		}
		else if (item != null && prefabBlankChat != "")
		{
			if (rightemptyprepath != prefabBlankChat)
			{
				rightemptypre?.Destroy();
				rightemptypre = new UiPanelBase();
				CreateRightEmptyAndPlayAsync(prefabBlankChat, item);
				rightemptyprepath = prefabBlankChat;
			}
			rightemptypre?.SetActive(visibility: true);
			if (texture != null)
			{
				SetTextureByPath(PhoneMsgModel.Instance.GetEmptyTexturePath(), texture);
			}
		}
		value = chatThemeConfig.Value;
		string bgTitle = value.BgTitle1;
		value = chatThemeConfig.Value;
		string prefabTitle = value.PrefabTitle1;
		UUITexture texture2 = GetTexture(12);
		UUIItem item2 = GetItem(17);
		if (bgTitle != "" && texture2 != null)
		{
			SetTextureByPath(bgTitle, texture2);
			title1pre?.SetActive(visibility: false);
		}
		else if (prefabTitle != "" && item2 != null)
		{
			if (title1prepath != prefabTitle)
			{
				title1pre?.Destroy();
				title1pre = new UiPanelBase();
				CreateTitle1AndPlayAsync(prefabTitle, item2);
				title1prepath = prefabTitle;
			}
			title1pre?.SetActive(visibility: true);
			if (texture2 != null)
			{
				SetTextureByPath(PhoneMsgModel.Instance.GetEmptyTexturePath(), texture2);
			}
		}
		value = chatThemeConfig.Value;
		string txtTitle = value.TxtTitle1;
		UUIText text = GetText(15);
		if (txtTitle != "" && text != null)
		{
			((UUIItem)text).SetColor(FColor.FromHex(txtTitle));
		}
		value = chatThemeConfig.Value;
		string bgLeftChat = value.BgLeftChat;
		value = chatThemeConfig.Value;
		string prefabLeftChat = value.PrefabLeftChat;
		UUITexture texture3 = GetTexture(11);
		UUIItem item3 = GetItem(16);
		if (bgLeftChat != "" && texture3 != null)
		{
			SetTextureByPath(bgLeftChat, texture3);
			leftchatpre?.SetActive(visibility: false);
		}
		else if (prefabLeftChat != "" && item3 != null)
		{
			if (leftchatprepath != prefabLeftChat)
			{
				leftchatpre?.Destroy();
				leftchatpre = new UiPanelBase();
				leftchatpre.CreateThenShowByPathAsync(prefabLeftChat, item3);
				leftchatprepath = prefabLeftChat;
			}
			leftchatpre?.SetActive(visibility: true);
			if (texture3 != null)
			{
				SetTextureByPath(PhoneMsgModel.Instance.GetEmptyTexturePath(), texture3);
			}
		}
		value = chatThemeConfig.Value;
		string bgFilterNml = value.BgFilterNml;
		value = chatThemeConfig.Value;
		string bgFilterHold = value.BgFilterHold;
		value = chatThemeConfig.Value;
		string bgFilterPress = value.BgFilterPress;
		UUISprite? sprite = GetSprite(14);
		AActor obj = ((sprite != null) ? ((UActorComponent)sprite).GetOwner() : null);
		UActorComponent obj2 = ((obj != null) ? obj.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISpriteTransition.StaticClass())) : null);
		UUISpriteTransition val = (UUISpriteTransition)(object)((obj2 is UUISpriteTransition) ? obj2 : null);
		if (val != null && bgFilterNml != "" && bgFilterHold != "" && bgFilterPress != "")
		{
			SetSpriteTransitionByPath(bgFilterNml, val, (EUISelectableSelectionState)0);
			SetSpriteTransitionByPath(bgFilterHold, val, (EUISelectableSelectionState)1);
			SetSpriteTransitionByPath(bgFilterPress, val, (EUISelectableSelectionState)2);
		}
		bool flag = PhoneMsgModel.Instance.IsDefaultTheme(themeId);
		UUITexture? texture4 = GetTexture(19);
		if (texture4 != null)
		{
			((UUIItem)texture4).SetUIActive(flag);
		}
		UUITexture? texture5 = GetTexture(20);
		if (texture5 != null)
		{
			((UUIItem)texture5).SetUIActive(!flag);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateTitle1AndPlayAsync_003Ed__32))]
	private UniTask CreateTitle1AndPlayAsync(string prefabPath, UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTitle1AndPlayAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.prefabPath = prefabPath;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTitle1AndPlayAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateRightEmptyAndPlayAsync_003Ed__33))]
	private UniTask CreateRightEmptyAndPlayAsync(string prefabPath, UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRightEmptyAndPlayAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.prefabPath = prefabPath;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRightEmptyAndPlayAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshRedDot()
	{
		GetItem(8).SetUIActive(PhoneMsgModel.Instance.IsChatShowHasRedDot());
	}

	private void OnFilterChanged()
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		PhoneMsgModel.Instance.SortChatPartnerAndMessages();
		List<int> allChatPartnerIds = PhoneMsgModel.Instance.GetAllChatPartnerIds();
		ChatPartnerTabItemDataList = new List<ChatPartnerTabItemData>();
		int count = allChatPartnerIds.Count;
		for (int i = 0; i < count; i++)
		{
			int chatPartnerId = allChatPartnerIds[i];
			if (PhoneMsgModel.Instance.IsThisChatPartnerCanShow(chatPartnerId))
			{
				ChatPartnerTabItemData item = new ChatPartnerTabItemData(chatPartnerId);
				ChatPartnerTabItemDataList.Add(item);
			}
		}
		if (PhoneMsgModel.Instance.SelectedFilterIdSet.Count != 0)
		{
			ChatPanel?.SetUiActive(visibility: false);
			GetItem(1).SetUIActive(true);
			CurSelectTogChatItem = null;
			CurrentShowShortMessageId = 0;
			EventSystem.Instance.Emit(EEventName.OnPhoneMsgChatTabClick, 0, 0);
		}
		ChatPartnerTabScroll?.DeselectPartner();
		CurSelectPartnerId = 0;
		UniTaskExtensions.Forget(RefreshTabsAndReselectAsync());
	}

	[AsyncStateMachine(typeof(_003CRefreshTabsAndReselectAsync_003Ed__36))]
	private UniTask RefreshTabsAndReselectAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabsAndReselectAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabsAndReselectAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		CharmPanel?.Destroy();
		CharmPanel = null;
		SeqPlayer?.Clear();
		SeqPlayer = null;
		title1SeqPlayer?.Clear();
		title1SeqPlayer = null;
		rightEmptySeqPlayer?.Clear();
		rightEmptySeqPlayer = null;
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		SetChatSelectPanelBlackMarkEnable(isEnable: false);
	}

	private void InitChatPartnerTabDataList()
	{
		PhoneMsgModel.Instance.SortChatPartnerAndMessages();
		List<int> allChatPartnerIds = PhoneMsgModel.Instance.GetAllChatPartnerIds();
		ChatPartnerTabItemDataList = new List<ChatPartnerTabItemData>();
		int count = allChatPartnerIds.Count;
		for (int i = 0; i < count; i++)
		{
			ChatPartnerTabItemData item = new ChatPartnerTabItemData(allChatPartnerIds[i]);
			ChatPartnerTabItemDataList.Add(item);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateAndRefreshChatPartnerTab_003Ed__40))]
	private UniTask CreateAndRefreshChatPartnerTab()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAndRefreshChatPartnerTab_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAndRefreshChatPartnerTab_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HandleSelectGridProxy(int partnerId)
	{
		if (CurSelectPartnerId == partnerId)
		{
			ChatPartnerTabScroll.DeselectPartner();
			CurSelectPartnerId = 0;
		}
		else
		{
			CurSelectPartnerId = partnerId;
			ChatPartnerTabScroll.SelectPartner(partnerId);
			ChatPartnerTabScroll.TryScrollToPartner(partnerId);
		}
	}

	public void OnGamepadFocusPartner(UUISelectableComponent component)
	{
		if (ChatPartnerTabScroll == null)
		{
			return;
		}
		int partnerIdByComponent = ChatPartnerTabScroll.GetPartnerIdByComponent(component);
		if (partnerIdByComponent != 0 && LastFocusedPartnerId != partnerIdByComponent)
		{
			LastFocusedPartnerId = partnerIdByComponent;
			if (CurSelectPartnerId != partnerIdByComponent)
			{
				CurSelectPartnerId = partnerIdByComponent;
				ChatPartnerTabScroll.SelectPartner(partnerIdByComponent);
				ChatPartnerTabScroll.TryScrollToPartner(partnerIdByComponent);
			}
		}
	}

	public void OnSelectUpdateChatPanel(int shortMessageId, TogChatTalkItem tog)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		CurSelectTogChatItem = tog;
		ChatPartnerTabScroll?.SetSelectedShortMsgId(shortMessageId);
		CheckAndCloseTips(shortMessageId);
		if (CurrentShowShortMessageId != shortMessageId)
		{
			UpdateChatPanel(shortMessageId);
		}
	}

	public void CheckAndCloseTips(int shortMessageId)
	{
	}

	public void OnHandleMessagesToDelete()
	{
		ScrollingTipsController.Instance.ShowTipsByTextId("Message_ForceCloseTips");
		CloseMe();
	}

	public void RefreshCurSelectChatTabTextShow(string lastChatText)
	{
		if (CurSelectTogChatItem != null && CurSelectTogChatItem.ShortMsgId == CurrentShowShortMessageId)
		{
			CurSelectTogChatItem.SetShowChatText(lastChatText);
		}
	}

	public void RefreshTargetChatItemText(int shortMessageId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentShowShortMessageId != shortMessageId)
		{
			Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(shortMessageId);
			int? num;
			if (!phoneMsgConfig.HasValue)
			{
				num = null;
			}
			else
			{
				ShortMessage value = phoneMsgConfig.Value;
				num = value.WhichChat;
			}
			int? num2 = num;
			if (num2.HasValue)
			{
				ChatPartnerTabScroll?.RefreshPartnerChatText(num2.Value, shortMessageId, EGetLastChatTextType.FromLastCanReadIndex);
				CurrentShowShortMessageId = shortMessageId;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CUpdateChatPanel_003Ed__50))]
	public UniTask UpdateChatPanel(int shortMessageId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateChatPanel_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.shortMessageId = shortMessageId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateChatPanel_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}

	private void OnSetClick()
	{
		if (ChatPanel != null && ChatPanel.GetIsPlaying)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Message_ForbidSetting");
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.PhoneMsgSettingView);
		}
	}

	private void LogReportOpenPhoneView(EPhoneMsgOpenWay openWay, EPhoneMsgViewType reason)
	{
		OnOpenPhoneViewLogEvent onOpenPhoneViewLogEvent = new OnOpenPhoneViewLogEvent();
		onOpenPhoneViewLogEvent.i_open_way = (int)openWay;
		onOpenPhoneViewLogEvent.i_reason = (int)reason;
		LogReportController.Instance.LogReport(onOpenPhoneViewLogEvent);
	}

	public PhoneSystemChatProxy GetProxy()
	{
		return Proxy;
	}

	public void SetChatSelectPanelBlackMarkEnable(bool isEnable)
	{
		ChatPartnerTabScroll?.SetAllDisplayingBlackMark(isEnable);
	}

	private void SelectAndScrollToChatPartner(int chatPartnerId)
	{
		if (ChatPartnerTabScroll != null && ChatPartnerTabScroll.GetGridIndexByPartnerId(chatPartnerId) >= 0)
		{
			CurSelectPartnerId = chatPartnerId;
			ChatPartnerTabScroll.SelectPartner(chatPartnerId);
		}
	}
}
