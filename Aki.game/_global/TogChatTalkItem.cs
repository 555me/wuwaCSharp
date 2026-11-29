using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhoneMessage;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TogChatTalkItem : SyncGridProxyAbstract<ChatTalkTabItemData>
{
	private enum EChatTalkComponent
	{
		TogSelf,
		SpriteLeftIconNormal,
		SpriteLeftIconSelect,
		TxtFirstTalkInfo,
		ItemRedDot,
		PanelSetAlpha,
		TexBg
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshShowChatText_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TogChatTalkItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TogChatTalkItem togChatTalkItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = togChatTalkItem.RefreshShowChatText(EGetLastChatTextType.FromReadIndex);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshShowChatText_003Ed__18>(ref val2, ref this);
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
	private struct _003CRefreshShowChatText_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TogChatTalkItem _003C_003E4__this;

		public EGetLastChatTextType type;

		private Awaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TogChatTalkItem togChatTalkItem = _003C_003E4__this;
			try
			{
				Awaiter<string> val;
				if (num != 0)
				{
					val = PhoneMsgModel.Instance.GetLastChatTextByShortMsgId(togChatTalkItem.ShortMsgId, type).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<string>, _003CRefreshShowChatText_003Ed__19>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				string result = val.GetResult();
				UUIText text = togChatTalkItem.GetText(3);
				if (text != null && ((UnrealObject)text).IsValid())
				{
					text.SetText(result, true);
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

	public int ShortMsgId;

	private LevelSequencePlayer? SeqPlayer;

	private ChatTalkTabItemData? CurData;

	private int AppliedThemeId = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickTogSelf)) };
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnEventSequence);
		EventSystem.Instance.Add(EEventName.OnPhoneMsgChatTabClick, (Delegate)new Action<int, int>(HandleSelected));
		EventSystem.Instance.Add(EEventName.OnPhoneMsgSetAsRead, (Delegate)new Action<int>(HandleSetAsRead));
		EventSystem.Instance.Add(EEventName.OnPhoneMsgSetReceived, (Delegate)new Action<int>(HandleSetAsRead));
		EventSystem.Instance.Add(EEventName.OnPhoneMsgChatShowChange, (Action)RefreshThemeOnChatShowChange);
		GetText(3).bGameRichText = true;
	}

	private void RefreshThemeOnChatShowChange()
	{
		RefreshByTheme(PhoneMsgModel.Instance.CurrentUsingChatThemeId);
	}

	protected override void OnBeforeDestroy()
	{
		SeqPlayer?.Clear();
		SeqPlayer = null;
		((FScriptDelegate)RootActor.OnSequencePlayEvent).Unbind();
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgChatTabClick, (Delegate)new Action<int, int>(HandleSelected));
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgSetAsRead, (Delegate)new Action<int>(HandleSetAsRead));
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgSetReceived, (Delegate)new Action<int>(HandleSetAsRead));
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgChatShowChange, (Action)RefreshThemeOnChatShowChange);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.PhoneMsgChatItemRedDot, GetItem(4), ShortMsgId);
	}

	public void RefreshByTheme(int themeId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		if (AppliedThemeId == themeId)
		{
			return;
		}
		Nullable chatThemeConfig = PhoneMsgConfig.Instance.GetChatThemeConfig(themeId);
		if (chatThemeConfig.HasValue)
		{
			AppliedThemeId = themeId;
			ChatTheme value = chatThemeConfig.Value;
			string togChatItemBNml = value.TogChatItemBNml;
			value = chatThemeConfig.Value;
			string togChatItemBHold = value.TogChatItemBHold;
			value = chatThemeConfig.Value;
			string togChatItemBPress = value.TogChatItemBPress;
			value = chatThemeConfig.Value;
			string togChatItemBSel = value.TogChatItemBSel;
			UUITexture? texture = GetTexture(6);
			AActor obj = ((texture != null) ? ((UActorComponent)texture).GetOwner() : null);
			UActorComponent obj2 = ((obj != null) ? obj.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggleTextureTransition.StaticClass())) : null);
			UUIExtendToggleTextureTransition val = (UUIExtendToggleTextureTransition)(object)((obj2 is UUIExtendToggleTextureTransition) ? obj2 : null);
			if (val != null && togChatItemBNml != "" && togChatItemBHold != "" && togChatItemBPress != "" && togChatItemBSel != "")
			{
				SetExtendToggleTextureTransitionByPath(togChatItemBNml, val, (EToggleTransitionState)0);
				SetExtendToggleTextureTransitionByPath(togChatItemBHold, val, (EToggleTransitionState)1);
				SetExtendToggleTextureTransitionByPath(togChatItemBPress, val, (EToggleTransitionState)2);
				SetExtendToggleTextureTransitionByPath(togChatItemBSel, val, (EToggleTransitionState)3);
				SetExtendToggleTextureTransitionByPath(togChatItemBSel, val, (EToggleTransitionState)4);
				SetExtendToggleTextureTransitionByPath(togChatItemBSel, val, (EToggleTransitionState)5);
			}
			value = chatThemeConfig.Value;
			string text = value.TogChatItemBTextcol(0);
			value = chatThemeConfig.Value;
			string text2 = value.TogChatItemBTextcol(1);
			value = chatThemeConfig.Value;
			string text3 = value.TogChatItemBTextcol(2);
			value = chatThemeConfig.Value;
			string text4 = value.TogChatItemBTextcol(3);
			UUIText? text5 = GetText(3);
			AActor obj3 = ((text5 != null) ? ((UActorComponent)text5).GetOwner() : null);
			UActorComponent obj4 = ((obj3 != null) ? obj3.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggleTextTransition.StaticClass())) : null);
			UUIExtendToggleTextTransition val2 = (UUIExtendToggleTextTransition)(object)((obj4 is UUIExtendToggleTextTransition) ? obj4 : null);
			if (val2 != null)
			{
				FExtendToggleTextTransitionState transitionState = val2.TransitionState;
				transitionState.UnCheckUnHoverState.bSetFontColor = true;
				transitionState.UnCheckHoverState.FontColor = FColor.FromHex(text);
				transitionState.UnCheckHoverState.bSetFontColor = true;
				transitionState.UnCheckHoverState.FontColor = FColor.FromHex(text2);
				transitionState.UnCheckPressedState.bSetFontColor = true;
				transitionState.UnCheckPressedState.FontColor = FColor.FromHex(text3);
				transitionState.CheckUnHoverState.bSetFontColor = true;
				transitionState.CheckUnHoverState.FontColor = FColor.FromHex(text4);
				transitionState.CheckHoverState.bSetFontColor = true;
				transitionState.CheckHoverState.FontColor = FColor.FromHex(text4);
				transitionState.CheckPressedState.bSetFontColor = true;
				transitionState.CheckPressedState.FontColor = FColor.FromHex(text4);
			}
		}
	}

	public void SetChangeAlpha(bool isEnable)
	{
		GetItem(5).SetAlpha(isEnable ? 0.5f : 1f);
	}

	public void HandleSelected(int messageId, int chatPartnerId)
	{
		SetToggleState(messageId == ShortMsgId);
	}

	public void HandleSetAsRead(int shortMessageId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		if (shortMessageId != ShortMsgId)
		{
			return;
		}
		PhoneMsgShortMsgData phoneMsgShortMsgDataByShortMsgId = PhoneMsgModel.Instance.GetPhoneMsgShortMsgDataByShortMsgId(ShortMsgId);
		Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(ShortMsgId);
		ShortMessage value = phoneMsgConfig.Value;
		switch ((EChatMsgType)value.FinallPopType)
		{
		case EChatMsgType.Task:
		{
			QuestNewModel instance = QuestNewModel.Instance;
			value = phoneMsgConfig.Value;
			if ((int)instance.GetQuestState(value.QuestId) == 3)
			{
				PlaySetFinishIconAnim();
			}
			break;
		}
		case EChatMsgType.Reward:
			if (phoneMsgShortMsgDataByShortMsgId != null && phoneMsgShortMsgDataByShortMsgId.IsReceived)
			{
				PlaySetFinishIconAnim();
			}
			break;
		default:
			PlaySetFinishIconAnim();
			break;
		}
	}

	private void PlaySetFinishIconAnim()
	{
		SeqPlayer?.StopSequenceByKey("Switch");
		SeqPlayer?.PlayLevelSequenceByName("Switch");
	}

	private void SetFinishIcon()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("PhoneMsgFinishIconSel");
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("PhoneMsgFinishIconNml");
		SetSpriteByPath(resourcePath2, GetSprite(1), setSize: false);
		SetSpriteByPath(resourcePath, GetSprite(2), setSize: false);
	}

	private void OnEventSequence(string sequenceName, string eventName)
	{
		if (eventName == "Switch")
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("PhoneMsgFinishIconSel");
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("PhoneMsgFinishIconNml");
			SetSpriteByPath(resourcePath2, GetSprite(1), setSize: false);
			SetSpriteByPath(resourcePath, GetSprite(2), setSize: false);
		}
	}

	public override void Refresh(ChatTalkTabItemData data)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		CurData = data;
		RedDotController.Instance.UnBindGivenUi(ERedDotName.PhoneMsgChatItemRedDot, GetItem(4), ShortMsgId);
		ShortMsgId = data.ShortMsgData.ShortMsgId;
		RedDotController.Instance.BindRedDot(ERedDotName.PhoneMsgChatItemRedDot, GetItem(4), null, ShortMsgId);
		if (data.IsFinish)
		{
			SetFinishIcon();
		}
		else
		{
			SetSpriteByPath(data.UnFinishIconNormal, GetSprite(1), setSize: false);
			SetSpriteByPath(data.UnFinishIconSelect, GetSprite(2), setSize: false);
		}
		UniTaskExtensions.Forget(RefreshShowChatText());
		RefreshByTheme(PhoneMsgModel.Instance.CurrentUsingChatThemeId);
		bool selectedVisualOnly = data.IsSelectedProvider?.Invoke(ShortMsgId) ?? false;
		SetSelectedVisualOnly(selectedVisualOnly);
	}

	public override void Clear()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.PhoneMsgChatItemRedDot, GetItem(4), ShortMsgId);
		SetToggleState(state: false);
	}

	[AsyncStateMachine(typeof(_003CRefreshShowChatText_003Ed__18))]
	public UniTask RefreshShowChatText()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshShowChatText_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshShowChatText_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshShowChatText_003Ed__19))]
	public UniTask RefreshShowChatText(EGetLastChatTextType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshShowChatText_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.type = type;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshShowChatText_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetShowChatText(string text)
	{
		GetText(3).SetText(text, true);
	}

	private void OnClickTogSelf(EToggleState toggleState)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (ShortMsgId != 0)
		{
			Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(ShortMsgId);
			if (phoneMsgConfig.HasValue)
			{
				SetToggleState(state: true);
				CurData?.OnClickChatItem?.Invoke(ShortMsgId, this);
				EventSystem instance = EventSystem.Instance;
				int shortMsgId = ShortMsgId;
				ShortMessage value = phoneMsgConfig.Value;
				instance.Emit(EEventName.OnPhoneMsgChatTabClick, shortMsgId, value.WhichChat);
			}
		}
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	public void SetSelectedVisualOnly(bool selected)
	{
		SetToggleState(selected);
	}
}
