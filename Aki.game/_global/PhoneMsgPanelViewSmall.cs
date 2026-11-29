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
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhoneMsgPanelViewSmall(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		BtnMask,
		BtnClose,
		PanelPhoneSystemChatPanel,
		ItemPopA,
		TexModelT,
		TxtTitle,
		PnlContentSkinTitle,
		TexSkinBg,
		TexSkinBgTopic,
		PnlPetContent
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCharmAndPlayAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgPanelViewSmall _003C_003E4__this;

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
			PhoneMsgPanelViewSmall CS_0024_003C_003E8__locals4 = _003C_003E4__this;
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCharmAndPlayAsync_003Ed__22>(ref val2, ref this);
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
	private struct _003CCreateTitle1AndPlayAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgPanelViewSmall _003C_003E4__this;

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
			PhoneMsgPanelViewSmall phoneMsgPanelViewSmall = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phoneMsgPanelViewSmall.title1pre.CreateThenShowByPathAsync(prefabPath, parentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTitle1AndPlayAsync_003Ed__24>(ref val2, ref this);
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
				UUIItem rootItem = phoneMsgPanelViewSmall.title1pre.GetRootItem();
				if (rootItem != null && ((UnrealObject)rootItem).IsValid())
				{
					phoneMsgPanelViewSmall.title1SeqPlayer?.Clear();
					phoneMsgPanelViewSmall.title1SeqPlayer = new LevelSequencePlayer(rootItem);
					phoneMsgPanelViewSmall.title1SeqPlayer.PlayLevelSequenceByName("Idle");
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
	private struct _003CLoadChatDataAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgPanelViewSmall _003C_003E4__this;

		private int _003CmsgId_003E5__2;

		private Awaiter<ShortMessageDisplayData?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgPanelViewSmall phoneMsgPanelViewSmall = _003C_003E4__this;
			try
			{
				Awaiter<ShortMessageDisplayData> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00be;
				}
				if (phoneMsgPanelViewSmall.MsgData != null && phoneMsgPanelViewSmall.MsgData.ShortMessage.HasValue)
				{
					PhoneMsgModel instance = PhoneMsgModel.Instance;
					ShortMessage value = phoneMsgPanelViewSmall.MsgData.ShortMessage.Value;
					_003CmsgId_003E5__2 = value.Id;
					val = instance.CreateShortMessageDisplayDataByShortMsgId(_003CmsgId_003E5__2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ShortMessageDisplayData>, _003CLoadChatDataAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00be;
				}
				phoneMsgPanelViewSmall.CloseMe();
				goto end_IL_000e;
				IL_00be:
				ShortMessageDisplayData result = val.GetResult();
				if (result == null)
				{
					Log.Instance.Error((ELogModule)319, (ELogAuthor)44, "PhoneMsgPanelViewSmall打开失败: 没有找到对应的ShortMessageDisplayData", default(ReadOnlySpan<(string, object)>));
					phoneMsgPanelViewSmall.CloseMe();
				}
				else
				{
					phoneMsgPanelViewSmall.ChatPanel.RefreshByData(result);
					OnOpenPhoneViewLogEvent logData = new OnOpenPhoneViewLogEvent
					{
						i_open_way = 6,
						i_reason = 2
					};
					LogReportController.Instance.LogReport(logData);
					phoneMsgPanelViewSmall.ChatPanel.LogReport(_003CmsgId_003E5__2, 2);
					if (!phoneMsgPanelViewSmall.MsgData.NeedShowTips)
					{
						phoneMsgPanelViewSmall.PlayLevelSequenceByName("Start_Small");
					}
					else
					{
						phoneMsgPanelViewSmall.PlayLevelSequenceByName("Start_Pop_Small");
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgPanelViewSmall _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgPanelViewSmall CS_0024_003C_003E8__locals27 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0159;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0264;
				}
				UniTask val2;
				if (!PhoneMsgModel.Instance.IsPhoneChatShowInitDone)
				{
					Log.Instance.Error((ELogModule)319, (ELogAuthor)44, "聊天气泡&背景未初始化完成，不能打开手机通讯大界面。", default(ReadOnlySpan<(string, object)>));
					CS_0024_003C_003E8__locals27.CloseMe();
				}
				else
				{
					CS_0024_003C_003E8__locals27.MsgData = CS_0024_003C_003E8__locals27.OpenParam as PhoneMsgPanelViewData;
					if (CS_0024_003C_003E8__locals27.MsgData != null && CS_0024_003C_003E8__locals27.MsgData.ShortMessage.HasValue)
					{
						CS_0024_003C_003E8__locals27.ChatPanel = new PhoneSystemChatPanel();
						CS_0024_003C_003E8__locals27.SeqPlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals27.RootItem);
						CS_0024_003C_003E8__locals27.PopTipViewA = new PhoneMsgTipViewA();
						UniTask[] array = new UniTask[2]
						{
							CS_0024_003C_003E8__locals27.ChatPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals27.GetItem(2)).GetOwner()),
							CS_0024_003C_003E8__locals27.PopTipViewA.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals27.GetItem(3)).GetOwner())
						};
						CS_0024_003C_003E8__locals27.ChatPanel.SetIsBigView(isbig: false);
						val2 = UniTask.WhenAll(array);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_0159;
					}
					CS_0024_003C_003E8__locals27.CloseMe();
				}
				goto end_IL_000e;
				IL_0159:
				val.GetResult();
				CS_0024_003C_003E8__locals27.GetItem(3).SetUIActive(CS_0024_003C_003E8__locals27.MsgData.NeedShowTips);
				if (CS_0024_003C_003E8__locals27.MsgData.NeedShowTips)
				{
					CS_0024_003C_003E8__locals27.PopTipViewA.OnRefreshByData(CS_0024_003C_003E8__locals27.MsgData.ShortMessage.Value);
				}
				UUIButtonComponent? button = CS_0024_003C_003E8__locals27.GetButton(1);
				if (button != null)
				{
					((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
				}
				if (!CS_0024_003C_003E8__locals27.MsgData.NeedForceReadAllMsg)
				{
					UUIButtonComponent? button2 = CS_0024_003C_003E8__locals27.GetButton(1);
					if (button2 != null)
					{
						((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(true);
					}
				}
				else if (CS_0024_003C_003E8__locals27.ChatPanel != null)
				{
					CS_0024_003C_003E8__locals27.ChatPanel.OnMsgReadFinished = (int shortMessageId) =>
					{
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0011: Unknown result type (might be due to invalid IL or missing references)
						UUIButtonComponent? button3 = CS_0024_003C_003E8__locals27.GetButton(1);
						if (button3 != null)
						{
							((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(true);
						}
					};
				}
				val2 = CS_0024_003C_003E8__locals27.LoadChatDataAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_0264;
				IL_0264:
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

	private PhoneMsgPanelViewData? MsgData;

	private PhoneSystemChatPanel? ChatPanel;

	private PhoneMsgTipViewA? PopTipViewA;

	private LevelSequencePlayer? SeqPlayer;

	private PhoneSystemCharm? CharmPanel;

	private string? charmPrepath = "";

	private UiPanelBase? title1pre;

	private UiPanelBase? rightchatpre;

	private string title1prepath = "";

	private string? rightchatprepath = "";

	private LevelSequencePlayer? title1SeqPlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUITexture)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickCloseBtn)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadChatDataAsync_003Ed__15))]
	private UniTask LoadChatDataAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadChatDataAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadChatDataAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPhoneMsgChatShowChange, (Action)RefreshChatShow);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgChatShowChange, (Action)RefreshChatShow);
	}

	protected override void OnBeforeShow()
	{
		GameSettingsDeviceRender.Instance.TemporaryDisableFrameGeneration("PhoneMsgPanelViewSmall");
		RefreshChatShow();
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
		UUIItem item = GetItem(9);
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

	[AsyncStateMachine(typeof(_003CCreateCharmAndPlayAsync_003Ed__22))]
	private UniTask CreateCharmAndPlayAsync(string spinepre, UUIItem petItem, int charmId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCharmAndPlayAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.spinepre = spinepre;
		obj.petItem = petItem;
		obj.charmId = charmId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCharmAndPlayAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshByTheme(int themeId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatThemeConfig = PhoneMsgConfig.Instance.GetChatThemeConfig(themeId);
		ChatTheme value = chatThemeConfig.Value;
		string bgTitleSmall = value.BgTitleSmall1;
		value = chatThemeConfig.Value;
		string prefabTitleSmall = value.PrefabTitleSmall1;
		UUITexture texture = GetTexture(4);
		UUIItem item = GetItem(6);
		if (bgTitleSmall != "" && texture != null)
		{
			SetTextureByPath(bgTitleSmall, texture);
			title1pre?.SetActive(visibility: false);
		}
		else if (prefabTitleSmall != "" && item != null)
		{
			if (title1prepath != prefabTitleSmall)
			{
				title1pre?.Destroy();
				title1pre = new UiPanelBase();
				CreateTitle1AndPlayAsync(prefabTitleSmall, item);
				title1prepath = prefabTitleSmall;
			}
			title1pre?.SetActive(visibility: true);
			if (texture != null)
			{
				SetTextureByPath(PhoneMsgModel.Instance.GetEmptyTexturePath(), texture);
			}
		}
		value = chatThemeConfig.Value;
		string txtTitle = value.TxtTitle1;
		UUIText text = GetText(5);
		if (txtTitle != "" && text != null)
		{
			((UUIItem)text).SetColor(FColor.FromHex(txtTitle));
		}
		bool flag = PhoneMsgModel.Instance.IsDefaultTheme(themeId);
		UUITexture? texture2 = GetTexture(7);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(flag);
		}
		UUITexture? texture3 = GetTexture(8);
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(!flag);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateTitle1AndPlayAsync_003Ed__24))]
	private UniTask CreateTitle1AndPlayAsync(string prefabPath, UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTitle1AndPlayAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.prefabPath = prefabPath;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTitle1AndPlayAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterHide()
	{
		GameSettingsDeviceRender.Instance.CancelTemporaryDisableFrameGeneration("PhoneMsgPanelViewSmall");
	}

	private void PlayLevelSequenceByName(string sequenceName)
	{
		SeqPlayer?.StopSequenceByKey(sequenceName);
		SeqPlayer?.PlayLevelSequenceByName(sequenceName);
	}

	protected override void OnBeforeDestroy()
	{
		CharmPanel?.Destroy();
		CharmPanel = null;
		SeqPlayer?.Clear();
		SeqPlayer = null;
		title1SeqPlayer?.Clear();
		title1SeqPlayer = null;
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}
}
