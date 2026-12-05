using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ChatOption : UiViewBase
{
	private class EChildType
	{
		public const int TitleText = 0;

		public const int PlayerInformationButton = 1;

		public const int MutePlayerButton = 2;

		public const int JoinBlackListButton = 3;

		public const int ReportButton = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckOpenPersonalRootView_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChatOption _003C_003E4__this;

		private Awaiter<ESdkCommunicationRestricted> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Invalid comparison between Unknown and I4
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChatOption chatOption = _003C_003E4__this;
			try
			{
				Awaiter<ESdkCommunicationRestricted> val;
				if (num != 0)
				{
					val = KuroSdkController.Instance.GetUserGeneratedContentRestricted(PlayerInfoModel.Instance.GetThirdPartyAccountId()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ESdkCommunicationRestricted>, _003CCheckOpenPersonalRootView_003Ed__16>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if ((int)val.GetResult() == 1)
				{
					KuroSdkController.Instance.OpenMessageBox(PlayerInfoModel.Instance.GetThirdPartyUserId(), (ESdkMessageBoxMode)3, (ESdkMessageBoxType)6, ESdkPrivilege.UserGeneratedContent);
				}
				else
				{
					UiManager.Instance.CloseView(EUiViewName.ChatOption);
					UiManager.Instance.CloseView(EUiViewName.ChatView);
					FriendModel instance = FriendModel.Instance;
					instance.SelectedPlayerId = chatOption.PlayerId;
					instance.ShowingView = EUiViewName.OnlineWorldHallView;
					PersonalInfoData personalData = PersonalOptionController.Instance.GetPersonalData();
					UiManager.Instance.OpenView(EUiViewName.PersonalRootView, personalData);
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

	private int? PlayerId;

	private FriendData? FriendData;

	private ChatOptionButton? MutePlayerButton;

	public ChatOption(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickJoinBlackListButton));
		num++;
		span2[num] = (4, new Action(OnClickReportButton));
		num++;
		span2[num] = (1, new Action(OnClickPlayerInformationButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		MutePlayerButton = new ChatOptionButton(GetItem(2));
		MutePlayerButton.SetClickCallBack(OnClickMutePlayerButton);
		PlayerId = OpenParam as int?;
		FriendData = FriendModel.Instance.GetFriendById(PlayerId.Value);
		if (FriendData != null)
		{
			UUIText text = GetText(0);
			LguiUtil.Instance.SetLocalText(text, "OptionTitle", new _003C_003Ez__ReadOnlySingleElementList<object>(FriendData.PlayerName));
			RefreshMuteText();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnAddMutePlayer, OnRefreshMutePlayer);
		EventSystem.Instance.Add<int>(EEventName.OnRemoveMutePlayer, OnRefreshMutePlayer);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAddMutePlayer, (Delegate)new Action<int>(OnRefreshMutePlayer));
		EventSystem.Instance.Remove(EEventName.OnRemoveMutePlayer, (Delegate)new Action<int>(OnRefreshMutePlayer));
	}

	private void OnRefreshMutePlayer(int playerId)
	{
		if (playerId == PlayerId)
		{
			RefreshMuteText();
		}
	}

	protected override void OnBeforeDestroy()
	{
		PlayerId = null;
		FriendData = null;
	}

	private void RefreshMuteText()
	{
		if (ChatModel.Instance.IsInMute(PlayerId.Value))
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("CancelMuteText"), (string)null);
			MutePlayerButton.RefreshButtonText(localTextNew);
		}
		else
		{
			string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("MuteText"), (string)null);
			MutePlayerButton.RefreshButtonText(localTextNew2);
		}
	}

	private void OnClickMutePlayerButton()
	{
		if (ChatModel.Instance.IsInMute(PlayerId.Value))
		{
			ChatController.Instance.ChatMutePlayerRequest(PlayerId.Value, bMute: false);
		}
		else
		{
			ChatController.Instance.ChatMutePlayerRequest(PlayerId.Value, bMute: true);
		}
		UiManager.Instance.CloseView(EUiViewName.ChatOption);
	}

	private void OnClickJoinBlackListButton()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BlockFriend);
		confirmBoxDataNew.SetTextArgs(FriendData.PlayerName);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			FriendController.Instance.RequestBlockPlayer(PlayerId.Value);
			UiManager.Instance.CloseView(EUiViewName.ChatOption);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickReportButton()
	{
		UiManager.Instance.CloseView(EUiViewName.ChatOption);
		FriendData friendById = FriendModel.Instance.GetFriendById(PlayerId.Value);
		ReportController.Instance.OpenReportView(friendById, EReportSourceType.PrivateRoom);
	}

	private void OnClickPlayerInformationButton()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CheckOpenPersonalRootView());
	}

	[AsyncStateMachine(typeof(_003CCheckOpenPersonalRootView_003Ed__16))]
	private UniTask CheckOpenPersonalRootView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckOpenPersonalRootView_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckOpenPersonalRootView_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
