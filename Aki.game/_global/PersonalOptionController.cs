using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Common.InputView.Controller;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[Controller(0)]
public class PersonalOptionController : UiControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass18_0
	{
		public PersonalInfoData data;

		internal void _003CCheckOpenLookCardView_003Eb__0(bool task)
		{
			UiManager.Instance.OpenView(EUiViewName.PersonalRootView, data);
		}

		internal void _003CCheckOpenLookCardView_003Eb__1(bool task)
		{
			UiManager.Instance.OpenView(EUiViewName.PersonalRootView, data);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckOpenLookCardView_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private _003C_003Ec__DisplayClass18_0 _003C_003E8__1;

		private Awaiter<ESdkCommunicationRestricted> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Invalid comparison between Unknown and I4
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<ESdkCommunicationRestricted> val;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass18_0();
					_003C_003E8__1.data = Instance.GetPersonalData();
					val = KuroSdkController.Instance.GetUserGeneratedContentRestricted(_003C_003E8__1.data.ThirdUserId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ESdkCommunicationRestricted>, _003CCheckOpenLookCardView_003Ed__18>(ref val, ref this);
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
				else if (UiManager.Instance.IsViewOpen(EUiViewName.FriendProcessView))
				{
					UniTaskExtensions.ContinueWith<bool>(UiManager.Instance.CloseViewAsync(EUiViewName.FriendProcessView), (Action<bool>)((bool task) =>
					{
						UiManager.Instance.OpenView(EUiViewName.PersonalRootView, _003C_003E8__1.data);
					}));
				}
				else if (UiManager.Instance.IsViewOpen(EUiViewName.OnlineProcessView))
				{
					UniTaskExtensions.ContinueWith<bool>(UiManager.Instance.CloseViewAsync(EUiViewName.OnlineProcessView), (Action<bool>)((bool task) =>
					{
						UiManager.Instance.OpenView(EUiViewName.PersonalRootView, _003C_003E8__1.data);
					}));
				}
				else
				{
					UiManager.Instance.OpenView(EUiViewName.PersonalRootView, _003C_003E8__1.data);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private Dictionary<int, Action>? OptionMap;

	private static PersonalOptionController? _Instance;

	public static PersonalOptionController Instance => _Instance;

	public PersonalOptionController()
	{
		InitOptionMap();
	}

	protected void InitOptionMap()
	{
		OptionMap = new Dictionary<int, Action>();
		OptionMap.TryAdd(1, OnClickShieldBtn);
		OptionMap.TryAdd(2, OnClickShieldBtn);
		OptionMap.TryAdd(3, OnClickBlockBtn);
		OptionMap.TryAdd(4, OnClickDeleteBtn);
		OptionMap.TryAdd(5, OnClickReportBtn);
		OptionMap.TryAdd(11, CopyUidClick);
		OptionMap.TryAdd(6, ChangeHeadIcon);
		OptionMap.TryAdd(7, ChangeCard);
		OptionMap.TryAdd(8, ChangeName);
		OptionMap.TryAdd(9, ChangeSign);
		OptionMap.TryAdd(10, SetBirth);
		OptionMap.TryAdd(12, LookCard);
		OptionMap.TryAdd(13, ChangeRemark);
		OptionMap.TryAdd(14, ChangePlayerTitle);
		OptionMap.TryAdd(15, OpenPersonalRootView);
		OptionMap.TryAdd(16, OpenFeedBackMainView);
	}

	public Action GetOptionFunc(EPersonalOptionDefine optionId)
	{
		if (OptionMap.Count == 0)
		{
			InitOptionMap();
		}
		OptionMap.TryGetValue((int)optionId, out Action value);
		return value;
	}

	private static void OnClickShieldBtn()
	{
		IPlayerData playerData;
		if (!UiManager.Instance.IsViewOpen(EUiViewName.OnlineProcessView))
		{
			IPlayerData cachePlayerData = FriendModel.Instance.CachePlayerData;
			playerData = cachePlayerData;
		}
		else
		{
			IPlayerData cachePlayerData = OnlineModel.Instance.CachePlayerData;
			playerData = cachePlayerData;
		}
		IPlayerData playerData2 = playerData;
		if (!FriendModel.Instance.IsMyFriend(playerData2.PlayerId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("NotFriendShieldTips");
		}
		else if (ChatModel.Instance.IsInMute(playerData2.PlayerId))
		{
			ChatController.Instance.ChatMutePlayerRequest(playerData2.PlayerId, bMute: false);
		}
		else
		{
			ChatController.Instance.ChatMutePlayerRequest(playerData2.PlayerId, bMute: true);
		}
	}

	private static void OnClickReportBtn()
	{
		IPlayerData playerData;
		if (!UiManager.Instance.IsViewOpen(EUiViewName.OnlineProcessView))
		{
			IPlayerData cachePlayerData = FriendModel.Instance.CachePlayerData;
			playerData = cachePlayerData;
		}
		else
		{
			IPlayerData cachePlayerData = OnlineModel.Instance.CachePlayerData;
			playerData = cachePlayerData;
		}
		IPlayerData friendData = playerData;
		ReportController.Instance.OpenReportView(friendData, EReportSourceType.FriendSystem);
	}

	private static void OnClickDeleteBtn()
	{
		FriendModel instance = FriendModel.Instance;
		IPlayerData playerData;
		if (!UiManager.Instance.IsViewOpen(EUiViewName.OnlineProcessView))
		{
			IPlayerData cachePlayerData = instance.CachePlayerData;
			playerData = cachePlayerData;
		}
		else
		{
			IPlayerData cachePlayerData = OnlineModel.Instance.CachePlayerData;
			playerData = cachePlayerData;
		}
		IPlayerData player = playerData;
		if (!instance.HasFriend(player.PlayerId))
		{
			GenericPromptController.Instance.ShowPromptByCode("NotOnFriendList");
			UiManager.Instance.CloseView(EUiViewName.FriendProcessView);
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DeleteFriend);
		confirmBoxDataNew.SetTextArgs(player.PlayerName);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			FriendController.Instance.RequestFriendDelete(player.PlayerId);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private static void OnClickBlockBtn()
	{
		FriendData player = FriendModel.Instance.CachePlayerData;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BlockFriend);
		confirmBoxDataNew.SetTextArgs(player.PlayerName);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			FriendController.Instance.RequestBlockPlayer(player.PlayerId);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private static void CopyUidClick()
	{
		GenericPromptController.Instance.ShowPromptByCode("CopiedMyUid");
		ULGUIBPLibrary.ClipBoardCopy(PlayerInfoModel.Instance.GetId().ToString());
	}

	private static void ChangeHeadIcon()
	{
		UiManager.Instance.OpenView(EUiViewName.PersonalEditView, EPersonalEditDefine.HeadPhoto);
	}

	private static void ChangeCard()
	{
		UiManager.Instance.OpenView(EUiViewName.PersonalEditView, EPersonalEditDefine.Card);
	}

	private static void ChangePlayerTitle()
	{
		UiManager.Instance.OpenView(EUiViewName.PersonalEditView, EPersonalEditDefine.PlayerTitle);
	}

	private static void OpenPersonalRootView()
	{
		UiManager.Instance.OpenView(EUiViewName.PersonalRootView, PersonalModel.Instance.GetPersonalInfoData());
		UiManager.Instance.CloseView(EUiViewName.PersonalOptionView);
	}

	private static void OpenFeedBackMainView()
	{
		UiManager.Instance.OpenView(EUiViewName.FeedbackRewardMainView);
		UiManager.Instance.CloseView(EUiViewName.PersonalOptionView);
	}

	private static void ChangeName()
	{
		CommonInputViewController.Instance.OpenSetRoleNameInputView();
	}

	private static void ChangeSign()
	{
		CommonInputViewController.Instance.OpenPersonalSignInputView();
	}

	private static void SetBirth()
	{
		if (!FunctionModel.Instance.IsOpen(10084))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BirthdaySet_OpenCondition_Tips");
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.PersonalBirthView);
		}
	}

	private static void LookCard()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CheckOpenLookCardView());
	}

	[AsyncStateMachine(typeof(_003CCheckOpenLookCardView_003Ed__18))]
	private static UniTask CheckOpenLookCardView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckOpenLookCardView_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckOpenLookCardView_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void ChangeRemark()
	{
		CommonInputViewController.Instance.OpenSetPlayerRemarkNameInputView();
	}

	public PersonalInfoData GetPersonalData()
	{
		PersonalInfoData personalInfoData = new PersonalInfoData();
		FriendData selectedPlayerOrItemInstance = FriendModel.Instance.GetSelectedPlayerOrItemInstance();
		if (selectedPlayerOrItemInstance != null)
		{
			personalInfoData.RoleShowList = selectedPlayerOrItemInstance.RoleShowList;
			personalInfoData.CardShowList = selectedPlayerOrItemInstance.CardShowList;
			personalInfoData.CurCardId = selectedPlayerOrItemInstance.CurCard;
			personalInfoData.Birthday = selectedPlayerOrItemInstance.Birthday;
			personalInfoData.IsBirthdayDisplay = selectedPlayerOrItemInstance.IsBirthdayDisplay;
			personalInfoData.CardDataList = selectedPlayerOrItemInstance.CardUnlockList;
			personalInfoData.Signature = selectedPlayerOrItemInstance.Signature;
			personalInfoData.HeadPhotoId = selectedPlayerOrItemInstance.PlayerHeadPhoto;
			personalInfoData.IsOtherData = true;
			personalInfoData.Name = selectedPlayerOrItemInstance.PlayerName;
			personalInfoData.PlayerId = selectedPlayerOrItemInstance.PlayerId;
			personalInfoData.Level = selectedPlayerOrItemInstance.PlayerLevel;
			personalInfoData.WorldLevel = selectedPlayerOrItemInstance.WorldLevel;
			personalInfoData.CurPlayerTitleId = selectedPlayerOrItemInstance.PlayerTitleId;
			personalInfoData.CurPlayerTitleLevel = selectedPlayerOrItemInstance.PlayerTitleStarLevel;
			personalInfoData.Sex = selectedPlayerOrItemInstance.PlayerSex;
			personalInfoData.ThirdUserId = selectedPlayerOrItemInstance.GetSdkUserId();
			personalInfoData.ThirdOnlineId = selectedPlayerOrItemInstance.GetSdkOnlineId();
		}
		else
		{
			PlayerDetails playerDetails = OnlineModel.Instance.CachePlayerData.PlayerDetails;
			List<RoleShowEntry> list = new List<RoleShowEntry>();
			foreach (RoleShowEntry roleShow in playerDetails.RoleShowList)
			{
				RoleShowEntry item = new RoleShowEntry(roleShow.RoleId, roleShow.Level);
				list.Add(item);
			}
			personalInfoData.RoleShowList = list;
			personalInfoData.CardShowList = new List<int>((IEnumerable<int>)playerDetails.CardShowList);
			personalInfoData.CurCardId = playerDetails.CurCard;
			personalInfoData.Birthday = playerDetails.Birthday;
			personalInfoData.IsBirthdayDisplay = playerDetails.DisplayBirthday;
			personalInfoData.CardDataList = OnlineModel.Instance.CachePlayerData.CardUnlockList;
			personalInfoData.Signature = playerDetails.Signature ?? "";
			personalInfoData.HeadPhotoId = playerDetails.HeadId;
			personalInfoData.IsOtherData = true;
			personalInfoData.Name = playerDetails.Name ?? "";
			personalInfoData.PlayerId = playerDetails.PlayerId;
			personalInfoData.Level = playerDetails.Level;
			personalInfoData.WorldLevel = playerDetails.CurWorldLevel;
			string thirdUserId = (Info.Instance.IsPs5Platform() ? playerDetails.PsnUserId : playerDetails.XboxUserId);
			personalInfoData.ThirdUserId = thirdUserId;
			string thirdOnlineId = (Info.Instance.IsPs5Platform() ? playerDetails.PsnOnlineId : playerDetails.XboxOnlineId);
			personalInfoData.ThirdOnlineId = thirdOnlineId;
			personalInfoData.CurPlayerTitleId = playerDetails.PlayerTitleId;
			personalInfoData.CurPlayerTitleLevel = playerDetails.PlayerTitleExtraParam;
			personalInfoData.Sex = playerDetails.Sex;
		}
		return personalInfoData;
	}

	public static PersonalOptionController GetOrCreateInstance()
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
		_Instance = new PersonalOptionController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PersonalOptionController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
