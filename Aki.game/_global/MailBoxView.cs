using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Mail;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MailBoxView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EMailComponents
	{
		public const int Caption = 0;

		public const int Dropdown = 1;

		public const int MailLoopScrollView = 2;

		public const int MailScrollItem = 3;

		public const int BtnReceive = 4;

		public const int BtnDelete = 5;

		public const int SprStar = 6;

		public const int TxtMainTitle = 7;

		public const int TxtMainPoster = 8;

		public const int TxtPostTime = 9;

		public const int PnlLimitTime = 10;

		public const int TxtLimitTime = 11;

		public const int Content1 = 12;

		public const int TxtMainContent = 13;

		public const int BtnPageLink = 14;

		public const int PnlReward = 15;

		public const int AttachItemList = 16;

		public const int AttachItem = 17;

		public const int BtnMailOp = 18;

		public const int PnlLeft = 19;

		public const int PnlRight = 20;

		public const int PnlEmpty = 21;

		public const int TogFavorite = 22;

		public const int PnlInsufficient = 23;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitMailScrollView_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MailBoxView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MailBoxView mailBoxView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mailBoxView.MailLoopScrollList = new DynamicScrollView<MailScrollItemNew, MailDynamicScrollItemNew, MailData>(mailBoxView.GetUIDynScrollViewComponent(2), mailBoxView.GetItem(3), new MailDynamicScrollItemNew(), mailBoxView.OnItemCreate);
					UniTask val = mailBoxView.MailLoopScrollList.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitMailScrollView_003Ed__28>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MailBoxView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MailBoxView mailBoxView = _003C_003E4__this;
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
						goto IL_00f9;
					}
					mailBoxView.DropDownList = new CommonDropDown<MailFilter, EMailFilter>(mailBoxView.GetItem(1), mailBoxView.CreateDropDownItemFunc, mailBoxView.CreateDropTitle);
					val2 = mailBoxView.DropDownList.Init();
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
				val2 = mailBoxView.InitMailScrollView();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
					return;
				}
				goto IL_00f9;
				IL_00f9:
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
	private struct _003CScrollToItemThenRefreshItem_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MailBoxView _003C_003E4__this;

		public int selectedIndex;

		public MailData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MailBoxView mailBoxView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = mailBoxView.MailLoopScrollList.ScrollToItemIndex(selectedIndex);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CScrollToItemThenRefreshItem_003Ed__50>(ref val2, ref this);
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
				MailScrollItemNew scrollItemFromIndex = mailBoxView.MailLoopScrollList.GetScrollItemFromIndex(selectedIndex);
				if (scrollItemFromIndex != null && !scrollItemFromIndex.IsInit)
				{
					scrollItemFromIndex.SelectTrigger = true;
				}
				else
				{
					scrollItemFromIndex?.OnSelected(fireEvent: true);
					mailBoxView.OnSelectMailItem(selectedIndex, data);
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

	private const int DEFAULT_MAIL_INDEX = 0;

	private const int HOUR_PER_DAY = 24;

	public MailData? SelectedMailData;

	private int SelectedMailIndex;

	private PopupCaptionItem Caption;

	private CommonDropDown<MailFilter, EMailFilter> DropDownList;

	private DynamicScrollView<MailScrollItemNew, MailDynamicScrollItemNew, MailData> MailLoopScrollList;

	private MailLinkButton LinkButton;

	private LoopScrollView<CSharpScript.Game.Module.Mail.RewardItem, TItem> AttachmentsLayout;

	private List<MailData> CurrentMailDataList;

	private EMailFilter CurrentFilterState = EMailFilter.FilterAll;

	private ButtonAndTextItem MailOpButton;

	private ButtonAndTextItem DeleteAllReadButton;

	private ButtonAndTextItem ReceiveAllRewardButton;

	private LevelSequencePlayer MailSwitchSequence;

	private UUIText InsufficientTipText;

	private UUIText EmptyTipText;

	protected override void OnRegisterComponent()
	{
		int num = 23;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIDynScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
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

	protected override void OnStart()
	{
		InitCaptionUiStyle();
		InitLinkButtonObj();
		InitFavoriteToggle();
		InitAttachmentList();
		InitDropDownList();
		InitMailOpButtonObj();
		DeleteAllReadButton = new ButtonAndTextItem(GetItem(5));
		DeleteAllReadButton.BindCallback(DeleteAllExhaustedMail);
		DeleteAllReadButton.RefreshText("DeleteReadedMail");
		ReceiveAllRewardButton = new ButtonAndTextItem(GetItem(4));
		ReceiveAllRewardButton.BindCallback(PickAllAccessibleAttachment);
		ReceiveAllRewardButton.RefreshText("GetAllItem");
		MailSwitchSequence = new LevelSequencePlayer(RootItem);
		Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：OnStartFinish", default(ReadOnlySpan<(string, object)>));
	}

	protected override void OnBeforeShow()
	{
		RefreshInsufficientSpaceTip();
		MailModel.Instance.ReloadMailList();
		EMailFilter[] filterTypeList = MailConfig.Instance.GetFilterTypeList();
		int defaultIndex = Math.Max(0, Array.IndexOf(filterTypeList, CurrentFilterState));
		if (CurrentMailDataList != null && SelectedMailData != null)
		{
			DropDownList.RefreshAllDropDownItem();
			MailDropDownItem mailDropDownItem = DropDownList.GetDropDownItemObject(DropDownList.GetSelectedIndex()) as MailDropDownItem;
			string selectedMailId = SelectedMailData.Id;
			CurrentMailDataList = new List<MailData>(mailDropDownItem.GetFilteredMailList());
			int num = CurrentMailDataList.FindIndex((MailData mail) => mail.Id == selectedMailId);
			num = ((num >= 0) ? num : 0);
			RefreshMailScrollList(CurrentMailDataList, num);
		}
		else
		{
			DropDownList.InitScroll(filterTypeList, GetMailFilterConfigData, defaultIndex);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<string, int>(EEventName.SelectedMail, CallBackSelected);
		EventSystem.Instance.Add<EMailAttachmentPickType>(EEventName.PickingAttachment, CallBackPickMailView);
		EventSystem.Instance.Add<string, bool>(EEventName.MailFavoriteChanged, CallBackMailFavoriteChanged);
		EventSystem.Instance.Add<IReadOnlyList<string>>(EEventName.DeletingMail, CallBackDeleteMailView);
		EventSystem.Instance.Add(EEventName.DeletingMailPassively, (Action)CallBackPassivelyDeleteMailView);
		EventSystem.Instance.Add(EEventName.AddingNewMail, (Action)CallBackAddMailView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SelectedMail, (Delegate)new Action<string, int>(CallBackSelected));
		EventSystem.Instance.Remove(EEventName.PickingAttachment, (Delegate)new Action<EMailAttachmentPickType>(CallBackPickMailView));
		EventSystem.Instance.Remove(EEventName.MailFavoriteChanged, (Delegate)new Action<string, bool>(CallBackMailFavoriteChanged));
		EventSystem.Instance.Remove(EEventName.DeletingMail, (Delegate)new Action<IReadOnlyList<string>>(CallBackDeleteMailView));
		EventSystem.Instance.Remove(EEventName.DeletingMailPassively, (Action)CallBackPassivelyDeleteMailView);
		EventSystem.Instance.Remove(EEventName.AddingNewMail, (Action)CallBackAddMailView);
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(22);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Remove((Action<EToggleState>)OnFavoriteToggleStateChanged);
		}
		Caption?.Destroy();
		DropDownList?.Destroy();
		LinkButton?.Destroy();
		MailLoopScrollList.ClearChildren();
		MailSwitchSequence.Clear();
	}

	private void InitCaptionUiStyle()
	{
		Caption = new PopupCaptionItem(GetItem(0));
		Caption.SetHelpBtnActive(state: true);
		Caption.SetCloseBtnActive(state: true);
		Caption.SetCloseCallBack(OnClickClose);
		Caption.SetTitle(TextConfig.Instance.GetTextById("Mail") ?? "");
	}

	private void InitDropDownList()
	{
		DropDownList.SetOnSelectCall(OnSelectDropItem);
	}

	[AsyncStateMachine(typeof(_003CInitMailScrollView_003Ed__28))]
	private UniTask InitMailScrollView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMailScrollView_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMailScrollView_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private MailScrollItemNew OnItemCreate(MailData data, UUIItem uiItem, int index)
	{
		MailScrollItemNew mailScrollItemNew = new MailScrollItemNew();
		mailScrollItemNew.BindSelectCall(OnSelectMailItem);
		mailScrollItemNew.BindGetSelectedIndexFunction(GetSelectedIndex);
		mailScrollItemNew.BindFavoriteClickCall(OnListMailFavoriteClick);
		return mailScrollItemNew;
	}

	private void InitLinkButtonObj()
	{
		LinkButton = new MailLinkButton(GetItem(14));
		LinkButton.ClickDelegate = OnClickLink;
		GetItem(14).SetUIActive(false);
	}

	private void InitFavoriteToggle()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(22);
		extendToggle.SetToggleState((EToggleState)0, false, false, false);
		UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(false);
		}
		extendToggle.OnStateChange.Add((Action<EToggleState>)OnFavoriteToggleStateChanged);
	}

	private void RefreshFavoriteToggle(MailData mailData)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(22);
		bool flag = mailData.CanShowFavoriteControl();
		UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(flag);
		}
		if (flag)
		{
			extendToggle.SetToggleState((EToggleState)(mailData.IsFavorite ? 1 : 0), false, false, false);
		}
	}

	private void RefreshInsufficientSpaceTip()
	{
		bool flag = CurrentFilterState == EMailFilter.FilterAll && MailModel.Instance.IsMailSpaceNearFull();
		GetItem(23).SetUIActive(flag);
		if (flag)
		{
			UUIText insufficientTipText = GetInsufficientTipText();
			LguiUtil.Instance.SetLocalTextNew(insufficientTipText, "Text_MailMaxTips_Text");
		}
	}

	private UUIText GetInsufficientTipText()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (InsufficientTipText != null)
		{
			return InsufficientTipText;
		}
		UUIItem item = GetItem(23);
		if (item == null)
		{
			return null;
		}
		AActor owner = ((UActorComponent)item).GetOwner();
		UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass())) : null);
		UUIText val = (UUIText)(object)((obj is UUIText) ? obj : null);
		if (val != null)
		{
			InsufficientTipText = val;
			return val;
		}
		int num = item.GetAttachUIChildren().Num();
		for (int i = 0; i < num; i++)
		{
			UUIItem attachUIChild = item.GetAttachUIChild(i);
			object obj2;
			if (attachUIChild == null)
			{
				obj2 = null;
			}
			else
			{
				AActor owner2 = ((UActorComponent)attachUIChild).GetOwner();
				obj2 = ((owner2 != null) ? owner2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass())) : null);
			}
			UUIText val2 = (UUIText)((obj2 is UUIText) ? obj2 : null);
			if (val2 != null)
			{
				InsufficientTipText = val2;
				return val2;
			}
		}
		return null;
	}

	private void RefreshEmptyTipText()
	{
		UUIText emptyTipText = GetEmptyTipText();
		if (emptyTipText != null)
		{
			string textStringId = ((CurrentFilterState == EMailFilter.FilterFavorite) ? "Text_NoCollectedMail_Text" : "Text_NoMail_Text");
			LguiUtil.Instance.SetLocalTextNew(emptyTipText, textStringId);
		}
	}

	private UUIText GetEmptyTipText()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (EmptyTipText != null)
		{
			return EmptyTipText;
		}
		UUIItem item = GetItem(21);
		if (item == null)
		{
			return null;
		}
		AActor owner = ((UActorComponent)item).GetOwner();
		UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass())) : null);
		UUIText val = (UUIText)(object)((obj is UUIText) ? obj : null);
		if (val != null)
		{
			EmptyTipText = val;
			return val;
		}
		int num = item.GetAttachUIChildren().Num();
		for (int i = 0; i < num; i++)
		{
			UUIItem attachUIChild = item.GetAttachUIChild(i);
			object obj2;
			if (attachUIChild == null)
			{
				obj2 = null;
			}
			else
			{
				AActor owner2 = ((UActorComponent)attachUIChild).GetOwner();
				obj2 = ((owner2 != null) ? owner2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass())) : null);
			}
			UUIText val2 = (UUIText)((obj2 is UUIText) ? obj2 : null);
			if (val2 != null)
			{
				EmptyTipText = val2;
				return val2;
			}
		}
		return null;
	}

	private void RequestMailFavoriteForMail(MailData mail, bool isFavorite, Action onFailed = null)
	{
		if (isFavorite && !mail.IsFavorite && MailModel.Instance.IsFavoriteMailFull())
		{
			MailController.ShowMailFloatTipsByTextKey("Text_CollectedMailMaxTips_Text");
			onFailed?.Invoke();
		}
		else if (!isFavorite && mail.NeedExpiredUnfavoriteConfirm())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ExpiredFavoriteMailUnfavoriteConfirm);
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				onFailed?.Invoke();
			};
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				MailController.RequestMailFavorite(mail.Id, isFavorite: false, onFailed);
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			MailController.RequestMailFavorite(mail.Id, isFavorite, onFailed);
		}
	}

	private void OnFavoriteToggleStateChanged(EToggleState state)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedMailData != null)
		{
			bool flag = (int)state == 1;
			EToggleState rollbackState = (EToggleState)(!flag);
			RequestMailFavoriteForMail(SelectedMailData, flag, () =>
			{
				//IL_000e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				GetExtendToggle(22).SetToggleState(rollbackState, false, false, false);
			});
		}
	}

	private void OnListMailFavoriteClick(int index, MailData data)
	{
		bool isFavorite = !data.IsFavorite;
		RequestMailFavoriteForMail(data, isFavorite, () =>
		{
			MailData mailInstanceById = MailModel.Instance.GetMailInstanceById(data.Id);
			if (mailInstanceById != null)
			{
				MailLoopScrollList.GetScrollItemFromIndex(index)?.Update(mailInstanceById, index);
			}
		});
	}

	private void CallBackMailFavoriteChanged(string mailId, bool isFavorite)
	{
		DropDownList.RefreshAllDropDownItem();
		MailData mailInstanceById = MailModel.Instance.GetMailInstanceById(mailId);
		if (mailInstanceById == null || CurrentMailDataList == null)
		{
			return;
		}
		if (CurrentFilterState == EMailFilter.FilterFavorite && !isFavorite)
		{
			MailDropDownItem dropDownItem = DropDownList.GetDropDownItemObject(DropDownList.GetSelectedIndex()) as MailDropDownItem;
			ReloadDisplayMailDataList(dropDownItem);
			int num = Math.Min(SelectedMailIndex, Math.Max(0, CurrentMailDataList.Count - 1));
			RefreshMailScrollList(CurrentMailDataList, num);
			SelectedMailData = ((num >= 0 && num < CurrentMailDataList.Count) ? CurrentMailDataList[num] : null);
			if (SelectedMailData != null)
			{
				OnSelectMailItem(num, SelectedMailData);
			}
			return;
		}
		int num2 = CurrentMailDataList.FindIndex((MailData mail) => mail.Id == mailId);
		if (num2 >= 0)
		{
			CurrentMailDataList[num2] = mailInstanceById;
			MailLoopScrollList.GetScrollItemFromIndex(num2)?.Update(mailInstanceById, num2);
		}
		if (SelectedMailData?.Id == mailId)
		{
			SelectedMailData = mailInstanceById;
			RefreshMailValidTime(mailInstanceById);
			RefreshFavoriteToggle(mailInstanceById);
			RefreshMailOpButtonState(mailInstanceById);
		}
	}

	private void InitMailOpButtonObj()
	{
		MailOpButton = new ButtonAndTextItem(GetItem(18));
		MailOpButton.BindCallback(OnClickMailOp);
	}

	private void InitAttachmentList()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(16);
		AActor owner = ((UActorComponent)GetItem(17)).GetOwner();
		AttachmentsLayout = new LoopScrollView<CSharpScript.Game.Module.Mail.RewardItem, TItem>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateAttachItem);
	}

	private CSharpScript.Game.Module.Mail.RewardItem CreateAttachItem()
	{
		return new CSharpScript.Game.Module.Mail.RewardItem
		{
			Onwner = this
		};
	}

	private MailDropDownItem CreateDropDownItemFunc(UUIItem uiItem, EMailFilter type)
	{
		return type switch
		{
			EMailFilter.FilterAll => (MailDropDownItem)new MailTotalDropDownItem(uiItem), 
			EMailFilter.FilterImportant => new MailImportantDropDownItem(uiItem), 
			EMailFilter.FilterUnScanned => new MailUnReadDropDownItem(uiItem), 
			EMailFilter.FilterFavorite => new MailFavoriteDropDownItem(uiItem), 
			_ => new MailTotalDropDownItem(uiItem), 
		};
	}

	private List<string> GetBatchDeletableMailIds()
	{
		List<MailData> currentMailDataList = CurrentMailDataList;
		List<string> list = new List<string>();
		if (CurrentFilterState == EMailFilter.FilterImportant)
		{
			foreach (MailData item in currentMailDataList)
			{
				if (item.GetWasScanned() && !item.IsFavorite && item.GetAttachmentStatus() != EMailAttachment.AttachmentRemained)
				{
					list.Add(item.Id);
				}
			}
		}
		else
		{
			foreach (MailData item2 in currentMailDataList)
			{
				if (item2.GetWasScanned() && !item2.IsFavorite && item2.GetMailLevel() != 2 && item2.GetAttachmentStatus() != EMailAttachment.AttachmentRemained)
				{
					list.Add(item2.Id);
				}
			}
		}
		return list;
	}

	private void DeleteAllExhaustedMail()
	{
		if (CurrentFilterState == EMailFilter.FilterFavorite)
		{
			MailController.ShowMailFloatTipsByTextKey("Text_NoDeletedMailsTips_Text");
			return;
		}
		List<string> deletingMailIds = GetBatchDeletableMailIds();
		if (deletingMailIds.Count <= 0)
		{
			MailController.ShowMailFloatTipsByTextKey("Text_NoDeletedMailsTips_Text");
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ScannedMailsBeingDeleted);
		Action value = () =>
		{
			MailController.RequestDeleteMail(deletingMailIds);
		};
		confirmBoxDataNew.FunctionMap[2] = value;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void PickAllAccessibleAttachment()
	{
		Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：一键领取", default(ReadOnlySpan<(string, object)>));
		if (CurrentFilterState == EMailFilter.FilterFavorite)
		{
			List<string> list = new List<string>();
			foreach (MailData currentMailData in CurrentMailDataList)
			{
				if (currentMailData.GetAttachmentStatus() == EMailAttachment.AttachmentRemained)
				{
					list.Add(currentMailData.Id);
				}
			}
			if (list.Count > 0)
			{
				MailController.RequestPickAttachment(list, EMailAttachmentPickType.PickAll);
			}
			else
			{
				MailController.ShowMailFloatTipsByTextKey("Text_NoRewardMailsTips_Text");
			}
			return;
		}
		List<MailData> mailList = MailModel.Instance.GetMailList();
		List<string> list2 = new List<string>();
		int num = ((CurrentFilterState != EMailFilter.FilterImportant) ? 1 : 2);
		foreach (MailData item in mailList)
		{
			if (item.GetAttachmentStatus() == EMailAttachment.AttachmentRemained && item.Level >= num)
			{
				list2.Add(item.Id);
			}
		}
		if (list2.Count > 0)
		{
			MailController.RequestPickAttachment(list2, EMailAttachmentPickType.PickAll);
			return;
		}
		switch (CurrentFilterState)
		{
		case EMailFilter.FilterAll:
			GenericPromptController.Instance.ShowPromptByCode("MailClearAllAttachment");
			break;
		case EMailFilter.FilterImportant:
			GenericPromptController.Instance.ShowPromptByCode("MailClearImportantAttachment");
			break;
		}
	}

	private void ClearMailSelection()
	{
		MailLoopScrollList.GetScrollItemFromIndex(SelectedMailIndex)?.OnDeselected(fireEvent: true);
		SelectedMailIndex = -1;
	}

	private void RefreshMailScrollList(List<MailData> mailList, int selectedIndex = 0)
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		ClearMailSelection();
		SelectedMailIndex = selectedIndex;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("selectedIndex", selectedIndex);
		buffer[1] = ("mailList长度", mailList?.Count);
		instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：刷新列表 RefreshMailScrollList", (ReadOnlySpan<(string, object)>)buffer);
		MailLoopScrollList.RefreshByData(mailList.ToArray());
		if (mailList.Count > 0)
		{
			GetItem(20).SetUIActive(true);
			GetItem(21).SetUIActive(false);
			ReceiveAllRewardButton.SetActive(visibility: true);
			DeleteAllReadButton.SetActive(CurrentFilterState == EMailFilter.FilterAll || CurrentFilterState == EMailFilter.FilterFavorite);
			ScrollToItemThenRefreshItem(mailList[selectedIndex], selectedIndex);
		}
		else
		{
			GetItem(20).SetUIActive(false);
			GetItem(21).SetUIActive(true);
			RefreshEmptyTipText();
			ReceiveAllRewardButton.SetActive(visibility: false);
			DeleteAllReadButton.SetActive(visibility: false);
			SelectedMailIndex = 0;
		}
		RefreshInsufficientSpaceTip();
	}

	[AsyncStateMachine(typeof(_003CScrollToItemThenRefreshItem_003Ed__50))]
	private UniTask ScrollToItemThenRefreshItem(MailData data, int selectedIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CScrollToItemThenRefreshItem_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.selectedIndex = selectedIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CScrollToItemThenRefreshItem_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshMailValidTime(MailData selectedMail)
	{
		if (selectedMail.IsFavorite)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(11), "Text_LastingTimeCollectedMax_Text");
			return;
		}
		if (selectedMail.GetMailLevel() == 2)
		{
			LguiUtil.Instance.SetLocalText(GetText(11), "ForeverValid");
			return;
		}
		long expiryTime = selectedMail.GetExpiryTime();
		double num = TimeUtil.Instance.CalculateHourGapBetweenNow(expiryTime, isFuture: true);
		double num2 = TimeUtil.Instance.CalculateMinuteGapBetweenNow(expiryTime, isFuture: true);
		if (num >= 24.0)
		{
			int num3 = TimeUtil.Instance.CalculateDayGapBetweenNow(expiryTime, isFuture: true);
			LguiUtil.Instance.SetLocalText(GetText(11), "AfterDayAutoDelete", new _003C_003Ez__ReadOnlySingleElementList<object>(num3.ToString("F0")));
			return;
		}
		if (num > 1.0)
		{
			LguiUtil.Instance.SetLocalText(GetText(11), "AfterTimeAutoDelete", new _003C_003Ez__ReadOnlySingleElementList<object>(num.ToString("F0")));
			return;
		}
		LguiUtil.Instance.SetLocalText(GetText(11), "AfterMinAutoDelete", new _003C_003Ez__ReadOnlySingleElementList<object>(num2.ToString("F0")));
		if (num2 < 1.0)
		{
			LguiUtil.Instance.SetLocalText(GetText(11), "AutoDeleteInOneMinute");
		}
	}

	private void RefreshMailAttachment(MailData selectedMail)
	{
		List<TItem> list = new List<TItem>();
		PbMailAttachment[] attachmentInfo = selectedMail.GetAttachmentInfo();
		foreach (PbMailAttachment val in attachmentInfo)
		{
			InventoryDefine.IGetItemData itemData = new InventoryDefine.GetItemData(val.Id, 0);
			list.Add(new TItem(itemData, val.Count));
		}
		AttachmentsLayout.ReloadData(list);
		GetItem(15).SetUIActive(list.Count > 0);
	}

	private void RefreshMailOpButtonState(MailData data)
	{
		if (data.GetAttachmentStatus() == EMailAttachment.AttachmentRemained)
		{
			MailOpButton.RefreshText("GetText");
			MailOpButton.RefreshEnable(isEnable: true);
		}
		else
		{
			MailOpButton.RefreshText("DeleteText");
			MailOpButton.RefreshEnable(isEnable: true);
		}
	}

	private void RefreshMailContentView(MailData data)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		GetText(7).SetText(data.Title, true);
		GetText(13).SetText(data.GetText(), true);
		GetText(13).bBestFit = false;
		GetText(8).SetText(data.Sender, true);
		GetText(9).SetText(TimeUtil.Instance.DateFormatString(data.Time), true);
		bool flag = data.GetSubContentJumpId() > 0 || !StringUtils.IsEmpty(data.GetSubUrl()) || data.IsQuestionMail();
		GetItem(14).SetUIActive(flag);
		if (flag)
		{
			string linkButtonTitle = data.GetLinkButtonTitle();
			Nullable mailToConfigById = MailConfig.Instance.GetMailToConfigById(data.GetSubContentJumpId());
			if (!StringUtils.IsEmpty(linkButtonTitle))
			{
				LinkButton.SetTitle(linkButtonTitle);
			}
			else if (mailToConfigById.HasValue)
			{
				MailLinkButton linkButton = LinkButton;
				MailTo value = mailToConfigById.Value;
				linkButton.SetTitleByTextKey(value.Description);
			}
			string subTextColor = data.GetSubTextColor();
			if (!StringUtils.IsEmpty(subTextColor))
			{
				LinkButton.SetColor(subTextColor);
			}
			LinkButton.SetJumpIcon(data.GetSubContentJumpId());
		}
		RefreshMailValidTime(data);
		RefreshMailAttachment(data);
		RefreshMailOpButtonState(data);
		RefreshFavoriteToggle(data);
		GetItem(6).SetUIActive(data.GetMailLevel() == 2);
		MailSwitchSequence.StopSequenceByKey("Switch", needEvent: false, toLastFrame: true);
		MailSwitchSequence.PlayLevelSequenceByName("Switch");
	}

	private MailDropDownTitle CreateDropTitle(UUIItem uiItem)
	{
		return new MailDropDownTitle(uiItem);
	}

	private MailFilter GetMailFilterConfigData(EMailFilter type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return MailModel.Instance.GetMailFilterConfigData(type);
	}

	private void CallBackSelected(string mailId, int configId)
	{
		int index = CurrentMailDataList.FindIndex((MailData value) => value.Id == mailId);
		MailLoopScrollList.GetScrollItemFromIndex(index).Update(CurrentMailDataList[index], index);
		MailModel.Instance.SetCurrentSelectMailId(mailId);
		if (SelectedMailData != null)
		{
			RefreshMailValidTime(SelectedMailData);
			RefreshFavoriteToggle(SelectedMailData);
		}
		Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：选择邮件", new ReadOnlySpan<(string, object)>(("mailId", (object)mailId)));
	}

	private void ReloadDisplayMailDataList(MailDropDownItem dropDownItem, int defaultSelectedIndex = 0)
	{
		CurrentMailDataList = new List<MailData>(dropDownItem.GetFilteredMailList());
		SelectedMailIndex = CurrentMailDataList.FindIndex((MailData value) => value.Id == SelectedMailData?.Id);
		SelectedMailIndex = ((SelectedMailIndex == -1) ? defaultSelectedIndex : SelectedMailIndex);
		SelectedMailIndex = MathUtils.Instance.Clamp(SelectedMailIndex, 0, Math.Max(0, CurrentMailDataList.Count - 1));
	}

	private void CallBackPickMailView(EMailAttachmentPickType pickType)
	{
		Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：CallBackPickMailView领取附件", default(ReadOnlySpan<(string, object)>));
		if (SelectedMailData == null)
		{
			return;
		}
		if (pickType == EMailAttachmentPickType.PickAll && CurrentMailDataList != null)
		{
			for (int i = 0; i < CurrentMailDataList.Count; i++)
			{
				MailData mailInstanceById = MailModel.Instance.GetMailInstanceById(CurrentMailDataList[i].Id);
				CurrentMailDataList[i] = mailInstanceById;
				MailLoopScrollList.GetScrollItemFromIndex(i)?.Update(mailInstanceById, i);
			}
		}
		else
		{
			int selectedMailIndex = SelectedMailIndex;
			MailData mailInstanceById2 = MailModel.Instance.GetMailInstanceById(SelectedMailData.Id);
			if (CurrentMailDataList != null && selectedMailIndex >= 0 && selectedMailIndex < CurrentMailDataList.Count)
			{
				CurrentMailDataList[selectedMailIndex] = mailInstanceById2;
			}
			MailLoopScrollList.GetScrollItemFromIndex(selectedMailIndex)?.Update(mailInstanceById2, selectedMailIndex);
		}
		SelectedMailData = MailModel.Instance.GetMailInstanceById(SelectedMailData.Id) ?? SelectedMailData;
		RefreshMailContentView(SelectedMailData);
		Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：CallBackPickMailView领取附件Finish", default(ReadOnlySpan<(string, object)>));
	}

	private void CallBackDeleteMailView(IReadOnlyList<string> deletedMails)
	{
		Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：CallBackDeleteMailView删除邮件", default(ReadOnlySpan<(string, object)>));
		if (SelectedMailData == null)
		{
			Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：CallBackDeleteMailView没有选择邮件,没有选择邮件的时候但是却删除了邮件", default(ReadOnlySpan<(string, object)>));
			return;
		}
		DropDownList.RefreshAllDropDownItem();
		if (DropDownList.GetDropDownItemObject(DropDownList.GetSelectedIndex()) is MailDropDownItem dropDownItem)
		{
			int defaultSelectedIndex = ((deletedMails.Count <= 1) ? SelectedMailIndex : 0);
			ReloadDisplayMailDataList(dropDownItem, defaultSelectedIndex);
			RefreshMailScrollList(CurrentMailDataList, SelectedMailIndex);
			SelectedMailData = ((SelectedMailIndex >= 0 && SelectedMailIndex < CurrentMailDataList.Count) ? CurrentMailDataList[SelectedMailIndex] : null);
			if (SelectedMailData != null)
			{
				OnSelectMailItem(SelectedMailIndex, SelectedMailData);
			}
			Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：CallBackDeleteMailView删除邮件结束", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void CallBackPassivelyDeleteMailView()
	{
		Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：CallBackPassivelyDeleteMailView被动删除邮件", default(ReadOnlySpan<(string, object)>));
		if (SelectedMailData == null)
		{
			Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：CallBackPassivelyDeleteMailView没有选择邮件", default(ReadOnlySpan<(string, object)>));
			return;
		}
		DropDownList.RefreshAllDropDownItem();
		if (DropDownList.GetDropDownItemObject(DropDownList.GetSelectedIndex()) is MailDropDownItem dropDownItem)
		{
			ReloadDisplayMailDataList(dropDownItem);
			RefreshMailScrollList(CurrentMailDataList, SelectedMailIndex);
			SelectedMailData = ((SelectedMailIndex >= 0 && SelectedMailIndex < CurrentMailDataList.Count) ? CurrentMailDataList[SelectedMailIndex] : null);
			if (SelectedMailData != null)
			{
				OnSelectMailItem(SelectedMailIndex, SelectedMailData);
			}
			Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：CallBackPassivelyDeleteMailView被动删除邮件结束", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void CallBackAddMailView()
	{
		Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：CallBackAddMailView,添加新邮件", default(ReadOnlySpan<(string, object)>));
		if (DropDownList.GetDropDownItemObject(DropDownList.GetSelectedIndex()) is MailDropDownItem dropDownItem)
		{
			DropDownList.RefreshAllDropDownItem();
			ReloadDisplayMailDataList(dropDownItem);
			RefreshMailScrollList(CurrentMailDataList, SelectedMailIndex);
			Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：CallBackAddMailView,添加新邮件结束", new ReadOnlySpan<(string, object)>(("CurrentMailDataList", (object)CurrentMailDataList)));
		}
	}

	private void OpenUrl(string link, string title = "", bool forceUseDefaultBrowser = false, bool ifLandscape = true)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("link", link);
		buffer[1] = ("title", title);
		buffer[2] = ("forceUseDefaultBrowser", forceUseDefaultBrowser);
		buffer[3] = ("ifLandscape", ifLandscape);
		instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：OpenUrl", (ReadOnlySpan<(string, object)>)buffer);
		if (forceUseDefaultBrowser)
		{
			string extendExternalUrl = PublicUtil.Instance.GetExtendExternalUrl(link, forceUseDefaultBrowser);
			MailModel.Instance.OpenWebBrowser(extendExternalUrl);
		}
		else if (KuroSdkController.Instance.CanUseSdk())
		{
			string extendExternalUrl2 = PublicUtil.Instance.GetExtendExternalUrl(link);
			KuroSdkController.Instance.SdkOpenUrlWnd(title, extendExternalUrl2, ifLandscape, transparent: false);
		}
		else
		{
			string extendExternalUrl3 = PublicUtil.Instance.GetExtendExternalUrl(link, isInternal: false);
			MailModel.Instance.OpenWebBrowser(extendExternalUrl3);
		}
	}

	private void OnClickLink()
	{
		MailController.RecordMailJumpLog(SelectedMailData);
		if (SelectedMailData.GetSubContentJumpId() > 0)
		{
			MailModel.Instance.SetCurrentSelectMailId(SelectedMailData.Id);
			MailController.OpenMailJumpView(SelectedMailData);
			return;
		}
		string title = ((SelectedMailData.GetSubTitle() == null) ? "" : SelectedMailData.GetSubTitle());
		if (SelectedMailData.IsQuestionMail())
		{
			OpenUrl(SelectedMailData.GetQuestionUrl(), title, SelectedMailData.GetUseDefaultBrowser(), SelectedMailData.GetIfLandscape());
			return;
		}
		string subUrl = SelectedMailData.GetSubUrl();
		if (!StringUtils.IsEmpty(subUrl))
		{
			OpenUrl(subUrl, title, SelectedMailData.GetUseDefaultBrowser(), SelectedMailData.GetIfLandscape());
		}
	}

	private void OnClickClose()
	{
		UiManager.Instance.CloseView(EUiViewName.MailBoxView);
	}

	private void OnSelectDropItem(int index, EMailFilter data)
	{
		CurrentFilterState = data;
		CurrentMailDataList = new List<MailData>((DropDownList.GetDropDownItemObject(index) as MailDropDownItem).GetFilteredMailList());
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("index", index);
		buffer[1] = ("this.CurrentMailDataList.length", CurrentMailDataList?.Count);
		instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：选择下拉item OnSelectDropItem", (ReadOnlySpan<(string, object)>)buffer);
		SelectedMailIndex = 0;
		RefreshMailScrollList(CurrentMailDataList);
	}

	private int GetSelectedIndex()
	{
		return SelectedMailIndex;
	}

	private void OnSelectMailItem(int index, MailData data)
	{
		if (index >= 0 && index < CurrentMailDataList.Count && data != null)
		{
			MailLoopScrollList.GetScrollItemFromIndex(SelectedMailIndex)?.OnDeselected(fireEvent: true);
			SelectedMailData = data;
			SelectedMailIndex = index;
			RefreshMailContentView(data);
			MailController.SelectedMail(data);
			data.SetWasScanned(1);
		}
	}

	private void OnClickMailOp()
	{
		if (SelectedMailData == null)
		{
			return;
		}
		MailData mail = MailModel.Instance.GetMailInstanceById(SelectedMailData.Id) ?? SelectedMailData;
		if (mail.GetAttachmentStatus() == EMailAttachment.AttachmentRemained)
		{
			MailController.RequestPickAttachment(new List<string> { mail.Id }, EMailAttachmentPickType.PickOne);
		}
		else if (mail.IsFavorite)
		{
			if (mail.NeedExpiredUnfavoriteConfirm())
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ExpiredFavoriteMailUnfavoriteConfirm);
				confirmBoxDataNew.FunctionMap[2] = () =>
				{
					MailController.RequestMailFavorite(mail.Id, isFavorite: false);
				};
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			}
			else
			{
				ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.FavoriteMailDeleteConfirm);
				confirmBoxDataNew2.FunctionMap[2] = () =>
				{
					MailController.RequestDeleteFavoriteMail(mail.Id);
				};
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
			}
		}
		else
		{
			ConfirmBoxDataNew confirmBoxDataNew3 = new ConfirmBoxDataNew(EConfirmBoxConfigId.OneMailBeingDeleted);
			Action value = () =>
			{
				MailController.RequestDeleteMail(new List<string> { mail.Id });
			};
			confirmBoxDataNew3.FunctionMap[2] = value;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew3);
		}
	}
}
