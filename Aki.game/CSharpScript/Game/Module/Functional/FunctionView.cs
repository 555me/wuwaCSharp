using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.InputView.Controller;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform.PlatformSdk;
using CSharpScript.Launcher.Update;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Functional;

public class FunctionView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class ECompDefine
	{
		public const int PlayerName = 0;

		public const int PlayerId = 1;

		public const int WorldLevel = 2;

		public const int HelpBtn = 3;

		public const int PlayerLevel = 4;

		public const int PlayerExp = 5;

		public const int BackBtn = 6;

		public const int EndBtn = 7;

		public const int MailBtn = 8;

		public const int ExpProgressBar = 9;

		public const int FuncDraggable = 10;

		public const int PlayerTexture = 11;

		public const int TimeButton = 12;

		public const int SetUpButton = 13;

		public const int CopyUidButton = 14;

		public const int NoticeBtn = 15;

		public const int RedTipsRightBtn = 16;

		public const int RedTipsLeftBtn = 17;

		public const int RedTipsRight = 18;

		public const int RedTipsLeft = 19;

		public const int PhotoBtn = 20;

		public const int HeadIconButton = 21;

		public const int MoreButton = 22;

		public const int Card = 23;

		public const int SignButton = 24;

		public const int SignText = 25;

		public const int BirthText = 26;

		public const int NameButton = 27;

		public const int TabRoot = 28;

		public const int GridItem = 29;

		public const int GridInsideLayout = 30;

		public const int PanelTabItem = 31;

		public const int OnlineButton = 32;

		public const int NetStateSprite = 33;

		public const int PersonalRedDot = 34;

		public const int PersonalTipItem = 35;

		public const int CopyUidButtonSprite = 36;

		public const int MobilePreDownloadBtn = 37;

		public const int PlayerTitleItem = 38;

		public const int DownLoadPanel = 39;

		public const int IntroductionBtn = 42;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FunctionView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FunctionView functionView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0134;
					}
					functionView.TitleItem = new PlayerTitleItem();
					functionView.TitleItem.CallBack = functionView.OpenPlayerTitleEditView;
					functionView.TitleItem.CanShowTip = false;
					val2 = functionView.TitleItem.CreateThenShowByActorAsync(((UActorComponent)functionView.GetItem(38)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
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
				functionView.RefreshPlayerTitle();
				functionView.BottomDownloadPanel = new FunctionResDownLoadItem();
				val2 = functionView.BottomDownloadPanel.CreateByActorAsync(((UActorComponent)functionView.GetItem(39)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
					return;
				}
				goto IL_0134;
				IL_0134:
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

	private NoCircleAttachView<int[], FunctionAttachItemGrid>? NoCircleExhibitionView;

	private FunctionTabLayout? TabLayout;

	private UUIItem? RedTipsLeftBtn;

	private UUIItem? RedTipsRightBtn;

	private UUIItem? RedTipsLeft;

	private UUIItem? RedTipsRight;

	private FunctionBottomButtonItem? BottomMailBtn;

	private FunctionBottomButtonItem? BottomNoticeBtn;

	private FunctionBottomButtonItem? BottomPhotoBtn;

	private FunctionBottomButtonItem? BottomSettingBtn;

	private FunctionBottomButtonItem? BottomIntroductionBtn;

	private PlayerTitleItem? TitleItem;

	private PreDownloadButtonItemB? BottomPreDownloadBtn;

	private FunctionResDownLoadItem? BottomDownloadPanel;

	private readonly Dictionary<int, FunctionAttachItemGrid> FunctionGridMap = new Dictionary<int, FunctionAttachItemGrid>();

	private List<int[]> DataList = new List<int[]>();

	private ICalculateData CalculateData;

	protected override void OnRegisterComponent()
	{
		int num = 41;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (21, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (22, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (23, typeof(UUITexture));
		num2++;
		span[num2] = (24, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (25, typeof(UUIText));
		num2++;
		span[num2] = (26, typeof(UUIText));
		num2++;
		span[num2] = (27, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIGridLayout));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (33, typeof(UUISprite));
		num2++;
		span[num2] = (34, typeof(UUIItem));
		num2++;
		span[num2] = (35, typeof(UUIItem));
		num2++;
		span[num2] = (36, typeof(UUISprite));
		num2++;
		span[num2] = (37, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (38, typeof(UUIItem));
		num2++;
		span[num2] = (39, typeof(UUIItem));
		num2++;
		span[num2] = (42, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 18;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(BackClick));
		num++;
		span2[num] = (7, new Action(EndClick));
		num++;
		span2[num] = (8, new Action(MailClick));
		num++;
		span2[num] = (3, new Action(HelpClick));
		num++;
		span2[num] = (12, new Action(TimeClick));
		num++;
		span2[num] = (13, new Action(SetUpClick));
		num++;
		span2[num] = (14, new Action(CopyUidClick));
		num++;
		span2[num] = (15, new Action(NoticeBtnClick));
		num++;
		span2[num] = (20, new Action(PhotoBtnClick));
		num++;
		span2[num] = (21, new Action(HeadIconButtonClick));
		num++;
		span2[num] = (22, new Action(MoreButtonClick));
		num++;
		span2[num] = (24, new Action(SignButtonClick));
		num++;
		span2[num] = (27, new Action(NameButtonClick));
		num++;
		span2[num] = (17, new Action(MoveToLeft));
		num++;
		span2[num] = (16, new Action(MoveToRight));
		num++;
		span2[num] = (32, new Action(OnClickOnlineButton));
		num++;
		span2[num] = (37, new Action(OnClickPreDownload));
		num++;
		span2[num] = (42, new Action(IntroductionClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshPlayerTitle()
	{
		TitleItem?.Refresh(PersonalModel.Instance.GetDressedPlayerTitleId(), PersonalModel.Instance.GetDressedPlayerTitleLevel(), PersonalModel.Instance.GetSex());
	}

	private void BackClick()
	{
		CloseMe();
	}

	private void EndClick()
	{
		ConfirmBoxController.Instance.ShowReturnLoginConfirmBox();
	}

	private void ReportBottomButtonClick(EFunctionBottomButtonType buttonType)
	{
		OnClickFunctionItemLogEvent onClickFunctionItemLogEvent = new OnClickFunctionItemLogEvent();
		onClickFunctionItemLogEvent.i_id = (int)buttonType;
		onClickFunctionItemLogEvent.i_type = 2;
		LogReportController.Instance.LogReport(onClickFunctionItemLogEvent);
	}

	private void NoticeBtnClick()
	{
		ReportBottomButtonClick(EFunctionBottomButtonType.Notice);
		KuroSdkController.Instance.OpenNotice();
	}

	private void MailClick()
	{
		ReportBottomButtonClick(EFunctionBottomButtonType.Mail);
		FunctionController.Instance.OpenFunctionRelateView(EFunctionType.Mail);
	}

	private void HelpClick()
	{
		WorldLevelController.Instance.OpenWorldLevelInfoView();
	}

	private void TimeClick()
	{
		ReportBottomButtonClick(EFunctionBottomButtonType.Time);
		UiManager.Instance.OpenView(EUiViewName.TimeOfDaySecondView);
	}

	private void SetUpClick()
	{
		ReportBottomButtonClick(EFunctionBottomButtonType.Setting);
		FunctionController.Instance.OpenFunctionRelateView(EFunctionType.Menu);
	}

	private void CopyUidClick()
	{
		GenericPromptController.Instance.ShowPromptByCode("CopiedMyUid");
		ULGUIBPLibrary.ClipBoardCopy(PlayerInfoModel.Instance.GetId().ToString());
	}

	private void PhotoBtnClick()
	{
		ReportBottomButtonClick(EFunctionBottomButtonType.Photograph);
		FunctionController.Instance.OpenFunctionRelateView(EFunctionType.Photograph);
	}

	private void IntroductionClick()
	{
		ReportBottomButtonClick(EFunctionBottomButtonType.GameIntroduction);
		FunctionController.Instance.OpenFunctionRelateView(EFunctionType.GameIntroduction);
	}

	private void HeadIconButtonClick()
	{
		if (FunctionModel.Instance.IsOpen(10060))
		{
			UiManager.Instance.OpenView(EUiViewName.PersonalRootView, PersonalModel.Instance.GetPersonalInfoData());
		}
	}

	private void MoreButtonClick()
	{
		UiManager.Instance.OpenView(EUiViewName.PersonalOptionView);
	}

	private void SignButtonClick()
	{
		CommonInputViewController.Instance.OpenPersonalSignInputView();
	}

	private void NameButtonClick()
	{
		CommonInputViewController.Instance.OpenSetRoleNameInputView();
	}

	private void OpenPlayerTitleEditView()
	{
		UiManager.Instance.OpenView(EUiViewName.PersonalEditView, EPersonalEditDefine.PlayerTitle);
	}

	private void MoveToLeft()
	{
		if (!NoCircleExhibitionView.MovingState() && NoCircleExhibitionView.GetCurrentSelectIndex() > 0)
		{
			int showItemIndex = NoCircleExhibitionView.GetCurrentSelectIndex() - 1;
			NoCircleExhibitionView.AttachToIndex(showItemIndex);
		}
	}

	private void MoveToRight()
	{
		if (!NoCircleExhibitionView.MovingState() && NoCircleExhibitionView.GetCurrentSelectIndex() < NoCircleExhibitionView.GetDataLength())
		{
			int showItemIndex = NoCircleExhibitionView.GetCurrentSelectIndex() + 1;
			NoCircleExhibitionView.AttachToIndex(showItemIndex);
		}
	}

	private void OnClickOnlineButton()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			ConfirmBoxDataNew confirmBoxDataNew = null;
			confirmBoxDataNew = ((!OnlineModel.Instance.GetIsMyTeam()) ? new ConfirmBoxDataNew(EConfirmBoxConfigId.QuitOnlineWorld) : new ConfirmBoxDataNew(EConfirmBoxConfigId.QuitOnlineWorldAndReduceTeam));
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				OnlineController.Instance.LeaveWorldTeamRequest(FunctionModel.Instance.PlayerId);
				CloseMe();
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void OnClickPreDownload()
	{
		ReportBottomButtonClick(EFunctionBottomButtonType.PreDownload);
		PreDownloadController.Instance.OnPreDownloadBtnClick(fromLogin: false);
	}

	protected override void OnStart()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		RedTipsLeftBtn = TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(17)).RootUIComp);
		RedTipsRightBtn = TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(16)).RootUIComp);
		RedTipsLeft = GetItem(19);
		RedTipsRight = GetItem(18);
		TabLayout = new FunctionTabLayout(GetItem(28));
		NoCircleExhibitionView = new NoCircleAttachView<int[], FunctionAttachItemGrid>(((UActorComponent)GetItem(10)).GetOwner());
		UUIItem item = GetItem(29);
		item.SetUIActive(false);
		ReSizeDragContentSize();
		NoCircleExhibitionView.CreateItems(((UActorComponent)item).GetOwner(), 0f, InitFunctionGrid);
		NoCircleExhibitionView.SetDragBeginCallback(HideRedTipsBtn);
		NoCircleExhibitionView.SetMoveMultiFactor(50f);
		NoCircleExhibitionView.SetPageLimitState(state: true);
		BottomMailBtn = new FunctionBottomButtonItem(((ULGUIBehaviour)GetButton(8)).RootUIComp.Get(), ERedDotName.FunctionMail);
		BottomNoticeBtn = new FunctionBottomButtonItem(((ULGUIBehaviour)GetButton(15)).RootUIComp.Get(), ERedDotName.FunctionNotice);
		BottomPhotoBtn = new FunctionBottomButtonItem(((ULGUIBehaviour)GetButton(20)).RootUIComp.Get(), ERedDotName.FunctionPhotograph);
		BottomSettingBtn = new FunctionBottomButtonItem(((ULGUIBehaviour)GetButton(13)).RootUIComp.Get(), ERedDotName.FunctionSetting);
		BottomIntroductionBtn = new FunctionBottomButtonItem(((ULGUIBehaviour)GetButton(42)).RootUIComp.Get(), ERedDotName.Introduction);
		BottomPreDownloadBtn = new PreDownloadButtonItemB(((ULGUIBehaviour)GetButton(37)).RootUIComp.Get());
		bool raycastTarget = FunctionModel.Instance.IsOpen(10060);
		UUIButtonComponent? button = GetButton(21);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetRaycastTarget(raycastTarget);
			}
		}
		RefreshEndButtonShowState();
		RefreshFunctionGrid();
		int currentSelectIndex = NoCircleExhibitionView.GetCurrentSelectIndex();
		RefreshRedDot(currentSelectIndex);
		TabLayout.SetToggleSelectByIndex(currentSelectIndex);
		if (Info.Instance.IsHomeConsolePlatform())
		{
			UUIButtonComponent? button2 = GetButton(14);
			if (button2 != null)
			{
				((UUISelectableComponent)button2).SetSelfInteractive(false);
			}
			UUISprite? sprite = GetSprite(36);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
	}

	private void ReSizeDragContentSize()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		UUIGridLayout? gridLayout = GetGridLayout(30);
		FVector2D val = ((gridLayout != null) ? gridLayout.GetCellSize() : FVector2D.ZeroVector);
		FVector2D val2 = ((gridLayout != null) ? gridLayout.GetSpacing() : FVector2D.ZeroVector);
		float num = val.X + val2.X;
		float num2 = (float)CalculateGridNum().HorizontalGridNum * num;
		if (!(num2 <= 0f))
		{
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetWidth(num2);
			}
		}
	}

	private void HideRedTipsBtn()
	{
		RedTipsRightBtn.SetUIActive(false);
		RedTipsLeftBtn.SetUIActive(false);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.CurWorldLevelChange, (Action)OnCurWorldLevelChange);
		EventSystem.Instance.Add(EEventName.OnSignChange, (Action)OnSignChange);
		EventSystem.Instance.Add(EEventName.OnNameChange, (Action)OnNameChange);
		EventSystem.Instance.Add(EEventName.OnHeadIconChange, (Delegate)new Action<int>(OnHeadIconChange));
		EventSystem.Instance.Add(EEventName.OnCardChange, (Action)OnCardChange);
		EventSystem.Instance.Add(EEventName.OnBirthChange, (Action)OnBirthChange);
		EventSystem.Instance.Add(EEventName.FunctionGridSelected, (Delegate)new Action<int>(OnFunctionGridSelected));
		EventSystem.Instance.Add(EEventName.OnPlayerTitleChange, (Action)RefreshPlayerTitle);
		EventSystem.Instance.Add<EVideoDownloadStatus>(EEventName.ResDownLoadStateRefresh, ResDownLoadStateRefresh);
		EventSystem.Instance.Add(EEventName.OnPreDownloadAvailableUpdate, (Action)OnPreDownloadUpdate);
		EventSystem.Instance.Emit(EEventName.OnFunctionViewShow);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.CurWorldLevelChange, (Action)OnCurWorldLevelChange);
		EventSystem.Instance.Remove(EEventName.OnSignChange, (Action)OnSignChange);
		EventSystem.Instance.Remove(EEventName.OnNameChange, (Action)OnNameChange);
		EventSystem.Instance.Remove(EEventName.OnHeadIconChange, (Delegate)new Action<int>(OnHeadIconChange));
		EventSystem.Instance.Remove(EEventName.OnCardChange, (Action)OnCardChange);
		EventSystem.Instance.Remove(EEventName.OnBirthChange, (Action)OnBirthChange);
		EventSystem.Instance.Remove(EEventName.OnPlayerTitleChange, (Action)RefreshPlayerTitle);
		EventSystem.Instance.Remove(EEventName.FunctionGridSelected, (Delegate)new Action<int>(OnFunctionGridSelected));
		EventSystem.Instance.Remove<EVideoDownloadStatus>(EEventName.ResDownLoadStateRefresh, ResDownLoadStateRefresh);
		EventSystem.Instance.Remove(EEventName.OnPreDownloadAvailableUpdate, (Action)OnPreDownloadUpdate);
	}

	private void OnCurWorldLevelChange()
	{
		RefreshWorldLevel();
	}

	private void OnSignChange()
	{
		RefreshSign();
	}

	private void OnNameChange()
	{
		string playerName = FunctionModel.Instance.GetPlayerName();
		if (playerName != null)
		{
			GetText(0).SetText(playerName, true);
		}
	}

	private void OnHeadIconChange(int headPhotoId)
	{
		RefreshHeadIcon();
	}

	private void OnCardChange()
	{
		RefreshCard();
	}

	private void OnBirthChange()
	{
		RefreshBirthDay();
	}

	private void OnFunctionGridSelected(int index)
	{
		RefreshRedDot(index);
		TabLayout.SetToggleSelectByIndex(index);
	}

	private void RefreshRedDot(int index)
	{
		RedTipsLeftBtn.SetUIActive(index > 0);
		RedTipsRightBtn.SetUIActive(index < NoCircleExhibitionView.GetDataLength() - 1);
		RedTipsLeft.SetUIActive(IsRedLeftBtnActive(index));
		RedTipsRight.SetUIActive(IsRedRightBtnActive(index));
	}

	private void RefreshEndButtonShowState()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = !CloudGameManager.Instance.IsCloudGame && !Info.Instance.IsPs5Platform() && (!Info.Instance.IsXboxPlatform() || Info.Instance.IsWinGDKPlatform());
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
	}

	private bool IsRedLeftBtnActive(int index)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < index; i++)
		{
			list.AddRange(DataList[i]);
		}
		foreach (int item in list)
		{
			ERedDotName? functionItemRedDotName = FunctionModel.Instance.GetFunctionItemRedDotName(item);
			if (functionItemRedDotName.HasValue)
			{
				RedDotBase redDot = RedDotModel.Instance.GetRedDot(functionItemRedDotName.Value);
				if (redDot != null && redDot.IsRedDotActive())
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsRedRightBtnActive(int index)
	{
		List<int> list = new List<int>();
		int i = index + 1;
		for (int count = DataList.Count; i < count; i++)
		{
			list.AddRange(DataList[i]);
		}
		foreach (int item in list)
		{
			ERedDotName? functionItemRedDotName = FunctionModel.Instance.GetFunctionItemRedDotName(item);
			if (functionItemRedDotName.HasValue)
			{
				RedDotBase redDot = RedDotModel.Instance.GetRedDot(functionItemRedDotName.Value);
				if (redDot != null && redDot.IsRedDotActive())
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void OnBeforeShow()
	{
		SetPlayerInfo();
		RefreshOtherButton();
		BindRedDot();
		RefreshOnlineButton();
		RefreshResDownLoadTopPanelState();
		GameSettingsDeviceRender.Instance.TemporaryDisableFrameGeneration("FunctionView");
	}

	protected override void OnAfterShow()
	{
		PrintCalculateData();
		TryShowParallelPackageUpdateBoxView();
	}

	protected override void OnAfterHide()
	{
		UnBindRedDot();
	}

	protected override void OnBeforeDestroy()
	{
		foreach (FunctionAttachItemGrid item in NoCircleExhibitionView.GetItems())
		{
			AddChild(item);
		}
		TabLayout.Destroy();
		BottomMailBtn.Destroy();
		BottomNoticeBtn.Destroy();
		BottomPhotoBtn.Destroy();
		BottomSettingBtn.Destroy();
		BottomIntroductionBtn.Destroy();
		TitleItem.Destroy();
		BottomPreDownloadBtn.Destroy();
		BottomDownloadPanel.EndShow();
		GameSettingsDeviceRender.Instance.CancelTemporaryDisableFrameGeneration("FunctionView");
	}

	private void BindRedDot()
	{
		BottomMailBtn.BindRedDot();
		BottomNoticeBtn.BindRedDot();
		BottomPhotoBtn.BindRedDot();
		BottomSettingBtn.BindRedDot();
		BottomIntroductionBtn.BindRedDot();
		BottomPreDownloadBtn.BindRedDot();
		RedDotController.Instance.BindRedDot(ERedDotName.PersonalizedInfo, GetItem(34));
	}

	private void UnBindRedDot()
	{
		BottomMailBtn.UnBindRedDot();
		BottomNoticeBtn.UnBindRedDot();
		BottomPhotoBtn.UnBindRedDot();
		BottomSettingBtn.UnBindRedDot();
		BottomIntroductionBtn.UnBindRedDot();
		BottomPreDownloadBtn.UnBindRedDot();
		RedDotController.Instance.UnBindGivenUi(ERedDotName.PersonalizedInfo, GetItem(34));
	}

	private void SetPlayerInfo()
	{
		RefreshPlayerName();
		RefreshPlayerLevelAndExp();
		RefreshWorldLevel();
		RefreshHeadIcon();
		RefreshCard();
		RefreshSign();
		RefreshBirthDay();
		RefreshPlayerTitle();
	}

	private void RefreshPlayerName()
	{
		string playerName = FunctionModel.Instance.GetPlayerName();
		GetText(0).SetText(playerName, true);
	}

	private void RefreshPlayerLevelAndExp()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		int? playerLevel = FunctionModel.Instance.GetPlayerLevel();
		if (!playerLevel.HasValue)
		{
			return;
		}
		LguiUtil.Instance.SetLocalText(GetText(4), "PlayerLevelNum", new _003C_003Ez__ReadOnlySingleElementList<object>(playerLevel));
		LguiUtil.Instance.SetLocalText(GetText(1), "UserId", new _003C_003Ez__ReadOnlySingleElementList<object>(FunctionModel.Instance.PlayerId));
		Nullable config = ConfigPlayerExpByPlayerLevel.GetConfig(playerLevel.Value, true);
		if (config.HasValue)
		{
			PlayerExp val = config.GetValueOrDefault();
			_ = val.LevelExp;
			if (true)
			{
				int? playerExp = FunctionModel.Instance.GetPlayerExp();
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(5);
				object[] array = new object[2] { playerExp, null };
				val = config.Value;
				array[1] = val.LevelExp;
				instance.SetLocalText(text, "ExpText", new _003C_003Ez__ReadOnlyArray<object>(array));
				UUISprite? sprite = GetSprite(9);
				float num = playerExp.Value;
				val = config.Value;
				sprite.SetFillAmount(num / (float)val.LevelExp);
			}
		}
	}

	private void RefreshWorldLevel()
	{
		LguiUtil.Instance.SetLocalText(GetText(2), "WorldLevelNum", new _003C_003Ez__ReadOnlySingleElementList<object>(WorldLevelModel.Instance.CurWorldLevel));
	}

	private void RefreshHeadIcon()
	{
		int? numberPropById = PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.HeadPhoto);
		if (!numberPropById.HasValue)
		{
			return;
		}
		UUITexture playerTexture = GetTexture(11);
		PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(numberPropById.Value);
		if (playerHeadData != null)
		{
			((UUIItem)playerTexture).SetUIActive(false);
			SetTextureShowUntilLoaded(playerHeadData.GetRoleHeadIconCircle(), playerTexture, (bool _) =>
			{
				((UUIItem)playerTexture).SetUIActive(true);
			});
			bool uIActive = PersonalModel.Instance.CheckCanShowPersonalTip();
			GetItem(35).SetUIActive(uIActive);
		}
	}

	private void RefreshCard()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		int curCardId = PersonalModel.Instance.GetCurCardId();
		Nullable config = ConfigBackgroundCardById.GetConfig(curCardId, true);
		if (config.HasValue)
		{
			BackgroundCard value = config.Value;
			SetTextureByPath(value.FunctionViewCardPath, GetTexture(23));
		}
	}

	private void RefreshSign()
	{
		string signature = PersonalModel.Instance.GetSignature();
		UUIText text = GetText(25);
		if (string.IsNullOrEmpty(signature))
		{
			LguiUtil.Instance.SetLocalText(text, "ClickToSetSign");
		}
		else
		{
			text.SetText(signature, true);
		}
	}

	private void RefreshBirthDay()
	{
		int birthday = PersonalModel.Instance.GetBirthday();
		UUIText text = GetText(26);
		if (birthday == 0)
		{
			LguiUtil.Instance.SetLocalText(text, "BirthDay", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { "--", "--" }));
			return;
		}
		int date = (int)Math.Floor((double)birthday / 100.0);
		int date2 = birthday % 100;
		string birthLocalText = PersonalConfig.Instance.GetBirthLocalText(date, EBirthDateType.MONTH);
		string birthLocalText2 = PersonalConfig.Instance.GetBirthLocalText(date2, EBirthDateType.DAY);
		LguiUtil.Instance.SetLocalText(text, "BirthDay", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { birthLocalText, birthLocalText2 }));
	}

	private void SetPanelTabItemStretchRight(float offsetValue)
	{
		UUIItem? item = GetItem(31);
		float stretchRight = item.GetStretchRight();
		item.SetStretchRight(stretchRight + offsetValue);
	}

	private void RefreshFunctionGrid()
	{
		CalculateData = CalculateGridNum();
		SetPanelTabItemStretchRight(CalculateData.OffsetWidth);
		int[] showFunctionIdList = FunctionModel.Instance.GetShowFunctionIdList();
		int num = showFunctionIdList.Length;
		int num2 = Math.Max(1, CalculateData.TotalGridNumber);
		DataList = new List<int[]>();
		if (num == 0)
		{
			DataList.Add(Array.Empty<int>());
		}
		else
		{
			int i;
			for (i = 0; i + num2 < num; i += num2)
			{
				int[] array = new int[num2];
				Array.Copy(showFunctionIdList, i, array, 0, num2);
				DataList.Add(array);
			}
			int[] array2 = new int[num - i];
			Array.Copy(showFunctionIdList, i, array2, 0, num - i);
			DataList.Add(array2);
		}
		int count = DataList.Count;
		TabLayout.RefreshTab(count);
		NoCircleExhibitionView.SetBoundDistance(0f);
		NoCircleExhibitionView.ReloadView(count, DataList.ToArray());
	}

	private FunctionAttachItemGrid InitFunctionGrid(AActor actor, int index, int showNum)
	{
		FunctionAttachItemGrid functionAttachItemGrid = new FunctionAttachItemGrid(actor);
		functionAttachItemGrid.SetNeedAnim(index == 0);
		FunctionGridMap[index] = functionAttachItemGrid;
		return functionAttachItemGrid;
	}

	private int GetTargetIndex(int functionId)
	{
		List<int[]> dataList = DataList;
		int result = -1;
		int i = 0;
		for (int count = dataList.Count; i < count; i++)
		{
			if (Array.Exists(dataList[i], (int id) => id == functionId))
			{
				result = i;
			}
		}
		return result;
	}

	public bool IsFunctionItemInCurrentPage(int functionId)
	{
		if (functionId <= 0 || NoCircleExhibitionView == null)
		{
			return false;
		}
		int targetIndex = GetTargetIndex(functionId);
		if (targetIndex >= 0)
		{
			return targetIndex == NoCircleExhibitionView.GetCurrentSelectIndex();
		}
		return false;
	}

	private void RefreshOnlineButton()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(32);
		Nullable val = ((button != null) ? new Nullable(((ULGUIBehaviour)button).RootUIComp) : ((Nullable)null));
		if (!GameModeModel.Instance.IsMulti)
		{
			if (val.HasValue)
			{
				UUIItem val2 = val.GetValueOrDefault().Get();
				if (val2 != null)
				{
					val2.SetUIActive(false);
				}
			}
			return;
		}
		if (val.HasValue)
		{
			UUIItem val3 = val.GetValueOrDefault().Get();
			if (val3 != null)
			{
				val3.SetUIActive(true);
			}
		}
		Nullable ping = OnlineModel.Instance.GetCurrentTeamListById(FunctionModel.Instance.PlayerId)?.PingState;
		RefreshPlayerPingItem(ping);
	}

	private void RefreshPlayerPingItem(Nullable ping)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Invalid comparison between Unknown and I4
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Invalid comparison between Unknown and I4
		UUISprite sprite = GetSprite(33);
		((UUIItem)sprite).SetUIActive(true);
		if (ping == (Nullable)0)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_SignalUnknown");
			SetSpriteByPath(resourcePath, sprite, setSize: false);
		}
		else if ((int)ping.GetValueOrDefault() == 1)
		{
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("SP_SignalGreat");
			SetSpriteByPath(resourcePath2, sprite, setSize: false);
		}
		else if ((int)ping.GetValueOrDefault() == 2)
		{
			string resourcePath3 = UiResourceConfig.Instance.GetResourcePath("SP_SignalGood");
			SetSpriteByPath(resourcePath3, sprite, setSize: false);
		}
		else if ((int)ping.GetValueOrDefault() == 3)
		{
			string resourcePath4 = UiResourceConfig.Instance.GetResourcePath("SP_SignalPoor");
			SetSpriteByPath(resourcePath4, sprite, setSize: false);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length > 1 || !int.TryParse(configParams[0], out var _))
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "功能菜单聚焦引导的ExtraParam配置错误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
			return null;
		}
		int num = int.Parse(configParams[0]);
		int targetIndex = GetTargetIndex(num);
		if (targetIndex == -1)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "功能菜单聚焦引导的ExtraParam配置错误, 检查functionId", new ReadOnlySpan<(string, object)>(("functionId", (object)num)));
			return null;
		}
		NoCircleExhibitionView.AttachToIndex(targetIndex, force: true);
		if (!FunctionGridMap.TryGetValue(targetIndex, out FunctionAttachItemGrid value))
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "功能菜单聚焦引导的ExtraParam配置错误, 检查functionId", new ReadOnlySpan<(string, object)>(("functionId", (object)num)));
			return null;
		}
		FunctionItem functionItem = value.GetFunctionItem(num);
		if (!functionItem.GetActive())
		{
			return null;
		}
		UUIItem buttonItem = functionItem.GetButtonItem();
		if (buttonItem == null)
		{
			return null;
		}
		return new UUIItem[2] { buttonItem, buttonItem };
	}

	private void RefreshOtherButton()
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		((UUISelectableComponent)GetButton(8)).SetSelfInteractive(FunctionModel.Instance.IsOpen(10020));
		((UUISelectableComponent)GetButton(12)).SetSelfInteractive(FunctionModel.Instance.IsOpen(10018));
		((UUISelectableComponent)GetButton(13)).SetSelfInteractive(FunctionModel.Instance.IsOpen(10019));
		((UUISelectableComponent)GetButton(15)).SetSelfInteractive(KuroSdkController.Instance.CanUseSdk() || PlatformSdkManagerNew.Instance.IsSdkOn);
		((UUISelectableComponent)GetButton(20)).SetSelfInteractive(FunctionModel.Instance.IsOpen(10049));
		bool uIActive = PreDownloadModel.Instance.IsPreDownloadAvailable() || PreDownloadModel.Instance.IsComplete();
		UUIButtonComponent? button = GetButton(37);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
		UUIButtonComponent? button2 = GetButton(42);
		bool uIActive2 = FunctionModel.Instance.IsOpen(10086) && FunctionModel.Instance.CheckExCondition(EFunctionType.GameIntroduction);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(uIActive2);
			}
		}
	}

	private void TryShowParallelPackageUpdateBoxView()
	{
		ParallelPackageController.Instance.TryShowParallelPackageUpdateConfirmBox(ParallelPackageDownloadBoxShowReason.Auto);
	}

	private void PrintCalculateData()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("剩余宽度", CalculateData.OffsetWidth);
		buffer[1] = ("显示数量", CalculateData.TotalGridNumber);
		instance.Info((ELogModule)50, (ELogAuthor)10, "功能开启界面Start阶段计算数据输出", (ReadOnlySpan<(string, object)>)buffer);
		ICalculateData calculateData = CalculateGridNum();
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("剩余宽度", calculateData.OffsetWidth);
		buffer2[1] = ("显示数量", calculateData.TotalGridNumber);
		instance2.Info((ELogModule)50, (ELogAuthor)10, "功能开启界面AfterShow阶段计算数据输出", (ReadOnlySpan<(string, object)>)buffer2);
	}

	private ICalculateData CalculateGridNum()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(29);
		UUIGridLayout? gridLayout = GetGridLayout(30);
		FVector2D cellSize = gridLayout.GetCellSize();
		FVector2D spacing = gridLayout.GetSpacing();
		FMargin padding = gridLayout.GetPadding();
		float width = item.GetWidth();
		float height = item.GetHeight();
		float num = (width - padding.Left - padding.Right) % (cellSize.X + spacing.X);
		int num2 = ((num >= cellSize.X) ? 1 : 0);
		int num3 = (int)Math.Floor((width - padding.Left - padding.Right) / (cellSize.X + spacing.X)) + num2;
		int num4 = (((height - padding.Top - padding.Bottom) % (cellSize.Y + spacing.Y) > cellSize.Y) ? 1 : 0);
		int val = (int)Math.Floor((height - padding.Top - padding.Bottom) / (cellSize.Y + spacing.Y)) + num4;
		float offsetWidth;
		if (num3 <= 0)
		{
			offsetWidth = 0f;
		}
		else
		{
			offsetWidth = ((num >= cellSize.X) ? (num - cellSize.X) : (num + spacing.X));
		}
		int num5 = Math.Max(1, num3);
		int num6 = Math.Max(1, val);
		return new CalculateData
		{
			TotalGridNumber = num5 * num6,
			OffsetWidth = offsetWidth,
			HorizontalGridNum = num5,
			VerticalGridNum = num6
		};
	}

	private void ResDownLoadStateRefresh(EVideoDownloadStatus state)
	{
		RefreshResDownLoadTopPanelState();
	}

	private void RefreshResDownLoadTopPanelState()
	{
		if (SubPackageDownLoadModel.Instance.NeedShowBattleViewButton())
		{
			BottomDownloadPanel?.SetUiActive(visibility: true);
			BottomDownloadPanel?.StartShow();
		}
		else
		{
			BottomDownloadPanel?.SetUiActive(visibility: false);
			BottomDownloadPanel?.EndShow();
		}
	}

	private void OnPreDownloadUpdate()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = PreDownloadModel.Instance.IsPreDownloadAvailable() || PreDownloadModel.Instance.IsComplete();
		UUIButtonComponent? button = GetButton(37);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
	}
}
