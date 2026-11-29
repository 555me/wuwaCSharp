using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FriendSearchView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum ECurrentSearchType
	{
		Uid,
		ThirdPartyId
	}

	private class EFriendSearchView
	{
		public const int SearchUIDTextInput = 0;

		public const int FunctionButtonItem = 1;

		public const int SearchConfirmBtn = 2;

		public const int ResultModelItem = 3;

		public const int ResultListLoopScrollView = 4;

		public const int ResultEmptyBox = 5;

		public const int SearchTypeButton = 6;

		public const int SearchTypeText = 7;

		public const int PlaceHolderText = 8;

		public const int DescText = 9;

		public const int NorSprite = 10;

		public const int HightSprite = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private void MoveNext()
		{
			try
			{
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

	private LoopScrollView<FriendItem, FriendItemSt>? ResultListLayout;

	private List<FriendItemSt> ResultList = new List<FriendItemSt>();

	private ECurrentSearchType CurrentSearchType;

	private ButtonAndSpriteItem? FunctionButtonItem;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITextInputComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickSearchConfirmBtn));
		num++;
		span2[num] = (6, new Action(OnClickSearchTypeButton));
		BtnBindInfo = list2;
	}

	private void OnClickSearchTypeButton()
	{
		CurrentSearchType = ((CurrentSearchType == ECurrentSearchType.Uid) ? ECurrentSearchType.ThirdPartyId : ECurrentSearchType.Uid);
		RefreshSearchTypeButton();
		RefreshPlaceHolderText();
		RefreshSearchColor();
		RefreshDescText();
	}

	private void RefreshSearchColor()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSearchType == ECurrentSearchType.ThirdPartyId)
		{
			string thirdPartySearchColor = UiResourceConfig.Instance.GetThirdPartySearchColor(EThirdPartySearchColorSet.Set1);
			string thirdPartySearchColor2 = UiResourceConfig.Instance.GetThirdPartySearchColor(EThirdPartySearchColorSet.Set2);
			((UUIItem)GetSprite(10)).SetColor(FColor.FromHex(thirdPartySearchColor));
			((UUIItem)GetSprite(11)).SetColor(FColor.FromHex(thirdPartySearchColor2));
		}
		else
		{
			((UUIItem)GetSprite(10)).SetColor(FColor.FromHex("E8E8E6FF"));
			((UUIItem)GetSprite(11)).SetColor(FColor.FromHex("FFFFFFFF"));
		}
	}

	private void RefreshPlaceHolderText()
	{
		if (KuroSdkController.Instance.SupportSwitchFriendSearchByThirdPartyId())
		{
			string textStringId = "";
			if (CurrentSearchType == ECurrentSearchType.ThirdPartyId)
			{
				if (Info.Instance.IsPs5Platform())
				{
					textStringId = "Search_PSN_ID_Tips";
				}
				else if (Info.Instance.IsXboxPlatform())
				{
					textStringId = "Search_Xbox_ID_Tips";
				}
			}
			else if (CurrentSearchType == ECurrentSearchType.Uid)
			{
				textStringId = "Search_UID_Tips";
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(8), textStringId);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "Search_UID_Tips");
		}
	}

	private void RefreshDescText()
	{
		if (KuroSdkController.Instance.SupportSwitchFriendSearchByThirdPartyId())
		{
			string textStringId = "";
			if (CurrentSearchType == ECurrentSearchType.ThirdPartyId)
			{
				if (Info.Instance.IsPs5Platform())
				{
					textStringId = "Search_PSN_ID_Result";
				}
				else if (Info.Instance.IsXboxPlatform())
				{
					textStringId = "Search_Xbox_ID_Result";
				}
			}
			else if (CurrentSearchType == ECurrentSearchType.Uid)
			{
				textStringId = "Search_UID_Result";
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(9), textStringId);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(9), "Search_UID_Result");
		}
	}

	private void RefreshSearchTypeButton()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance.SupportSwitchFriendSearchByThirdPartyId())
		{
			((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(true);
			string textStringId = "";
			if (CurrentSearchType == ECurrentSearchType.ThirdPartyId)
			{
				if (Info.Instance.IsPs5Platform())
				{
					textStringId = "PlayStationSearch";
				}
				else if (Info.Instance.IsXboxPlatform())
				{
					textStringId = "XboxSearch";
				}
			}
			else if (CurrentSearchType == ECurrentSearchType.Uid)
			{
				textStringId = "NormalSearch";
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(7), textStringId);
		}
		else
		{
			((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(false);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.SearchPlayerInfo, CallBackSearchPlayer);
		EventSystem.Instance.Add<int>(EEventName.ApplicationSent, CallBackApplicationSent);
		EventSystem.Instance.Add<EFriendItemOperation, IReadOnlyList<int>>(EEventName.ApplicationHandled, CallBackApplyPlayer);
		EventSystem.Instance.Add<int>(EEventName.OnAddMutePlayer, RefreshItemMuteState);
		EventSystem.Instance.Add<int>(EEventName.OnRemoveMutePlayer, RefreshItemMuteState);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SearchPlayerInfo, (Delegate)new Action<int>(CallBackSearchPlayer));
		EventSystem.Instance.Remove(EEventName.ApplicationSent, (Delegate)new Action<int>(CallBackApplicationSent));
		EventSystem.Instance.Remove(EEventName.ApplicationHandled, (Delegate)new Action<EFriendItemOperation, IReadOnlyList<int>>(CallBackApplyPlayer));
		EventSystem.Instance.Remove(EEventName.OnAddMutePlayer, (Delegate)new Action<int>(RefreshItemMuteState));
		EventSystem.Instance.Remove(EEventName.OnRemoveMutePlayer, (Delegate)new Action<int>(RefreshItemMuteState));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		bool flag = !Info.Instance.IsHomeConsolePlatform();
		if (flag)
		{
			FunctionButtonItem = new ButtonAndSpriteItem(GetItem(1));
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem item2 = GetItem(3);
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(4);
		AActor owner = ((UActorComponent)item2).GetOwner();
		ResultListLayout = new LoopScrollView<FriendItem, FriendItemSt>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateResultItem, isAsync: true);
		GetInputText(0).OnTextChange.Bind((Action<string>)SetClearOrPaste);
		FriendModel instance = FriendModel.Instance;
		instance.ClearFriendSearchResults();
		ResultList = FriendController.Instance.CreateFriendItemSt(instance.GetFriendSearchResultListIds(), EFriendItemOperation.Default);
		RefreshShow();
	}

	protected override void OnAfterHide()
	{
		FriendModel instance = FriendModel.Instance;
		instance.ClearApplyFriendList();
		instance.ClearApproveFriendList();
		instance.ClearRefuseFriendList();
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetInputText(0).OnTextChange).Unbind();
		FriendModel.Instance.ResetShowingView();
	}

	private FriendItem CreateResultItem()
	{
		return new FriendItem(ViewInfo.Name);
	}

	private void RefreshShow()
	{
		if (ResultList.Count > 0)
		{
			ResultListLayout.RefreshByData(ResultList);
		}
		RefreshUiComponents();
		RefreshSearchTypeButton();
		RefreshPlaceHolderText();
		RefreshSearchColor();
		RefreshDescText();
	}

	private void RefreshUiComponents()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		GetInputText(0).SetText("", false);
		SetClearOrPaste("");
		GetItem(5).SetUIActive(ResultList.Count <= 0);
		((ULGUIBehaviour)GetLoopScrollViewComponent(4)).RootUIComp.Get().SetUIActive(ResultList.Count > 0);
	}

	private void SetClearOrPaste(string text)
	{
		if (FunctionButtonItem != null)
		{
			if (GetInputText(0).GetText() == "")
			{
				FunctionButtonItem.RefreshSprite("SP_Paste");
				FunctionButtonItem.BindCallback(OnClickPasteBtn);
			}
			else
			{
				FunctionButtonItem.RefreshSprite("SP_Clear");
				FunctionButtonItem.BindCallback(OnClickClearBtn);
			}
		}
	}

	private void OnClickClearBtn()
	{
		GetInputText(0).SetText("", false);
		SetClearOrPaste("");
	}

	private void OnClickPasteBtn()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		string pasteTarget = "";
		if (Platform.Instance.IsCloudGame())
		{
			UUITextInputComponent inputText = GetInputText(0);
			UKuroCloudGameWrapper.ClipBoardPaste();
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float delta) =>
			{
				ULGUIBPLibrary.ClipBoardPaste(ref pasteTarget);
				if (pasteTarget != "")
				{
					inputText.SetText(pasteTarget, false);
					SetClearOrPaste("");
				}
			}), 200f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			UUITextInputComponent inputText2 = GetInputText(0);
			ULGUIBPLibrary.ClipBoardPaste(ref pasteTarget);
			if (pasteTarget != "")
			{
				inputText2.SetText(pasteTarget, false);
				SetClearOrPaste("");
			}
		}
	}

	private void OnClickSearchConfirmBtn()
	{
		FriendModel instance = FriendModel.Instance;
		instance.ClearApplyFriendList();
		instance.ClearApproveFriendList();
		instance.ClearRefuseFriendList();
		string text = GetInputText(0).GetText();
		if (text.Length <= 0)
		{
			return;
		}
		if (CurrentSearchType == ECurrentSearchType.Uid)
		{
			int result = 0;
			if (int.TryParse(text, out result))
			{
				FriendController.Instance.RequestSearchPlayerBasicInfo(result);
			}
			else
			{
				GenericPromptController.Instance.ShowPromptByCode("InvalidUserId");
			}
		}
		else
		{
			FriendController.Instance.RequestSearchPlayerBasicInfoBySdkId(text);
		}
	}

	private void CallBackSearchPlayer(int playerId)
	{
		ResultList = FriendController.Instance.CreateFriendItemSt(new List<int> { playerId }, EFriendItemOperation.Default);
		RefreshShow();
	}

	private void CallBackApplicationSent(int playerId)
	{
		ResultList = FriendController.Instance.CreateFriendItemSt(new List<int> { playerId }, EFriendItemOperation.SendApply);
		RefreshShow();
	}

	private void CallBackApplyPlayer(EFriendItemOperation operation, IReadOnlyList<int> ids)
	{
		ResultList = FriendController.Instance.CreateFriendItemSt(ids, operation);
		RefreshShow();
	}

	private void RefreshItemMuteState(int playerId)
	{
		for (int i = 0; i < ResultList.Count; i++)
		{
			if (ResultList[i].Id == playerId)
			{
				ResultListLayout.UnsafeGetGridProxy(i)?.RefreshMute();
				break;
			}
		}
	}
}
