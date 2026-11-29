using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.InputView;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TutorialView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public enum ETutorialsComponents
	{
		UUIItemCaptionList,
		UUIItemInputBox,
		DynScrollView,
		PnlList,
		PnlRight,
		UUIItemEmpty,
		TexPicture,
		TxtArea,
		PnlOffset,
		TxtSubTitle,
		TxtTutorials,
		PnlBottom,
		PnlPages,
		UUIItemPagesDot,
		BtnArrowL,
		BtnArrowR
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TutorialView _003C_003E4__this;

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
			TutorialView tutorialView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					tutorialView.ItemScrollView = new DynamicScrollView<TutorialDataItem, TutorialDynItem, TutorialItemData>(tutorialView.GetUIDynScrollViewComponent(2), tutorialView.GetItem(3), new TutorialDynItem(), tutorialView.OnCreateTutorialItemView);
					UniTask val = tutorialView.ItemScrollView.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val2, ref this);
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
	private struct _003CRefreshItemDetailWhenNeed_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int selectItemIndex;

		public TutorialView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TutorialView tutorialView = _003C_003E4__this;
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
						goto IL_00ea;
					}
					val2 = TimerSystem.GameplayTimeInstance.Wait(20f, (Stat)null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshItemDetailWhenNeed_003Ed__24>(ref val, ref this);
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
				if (selectItemIndex > -1)
				{
					val2 = tutorialView.ItemScrollView.ScrollToItemIndex(selectItemIndex);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshItemDetailWhenNeed_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_00ea;
				}
				goto IL_00f1;
				IL_00ea:
				val.GetResult();
				goto IL_00f1;
				IL_00f1:
				tutorialView.ItemScrollView?.GetScrollItemFromIndex((selectItemIndex > -1) ? selectItemIndex : 0).OnSelected(fireEvent: true);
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

	public bool IsOpenedByGuide;

	private TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	private DynamicScrollView<TutorialDataItem, TutorialDynItem, TutorialItemData>? ItemScrollView;

	private GenericLayoutNew<TutorialPageItem>? PageDotLayout;

	private CommonSearchComponent? SearchComponent;

	private ETutorialType? CurrentSelectType;

	private UUIExtendToggle? NowSelectedToggle;

	private List<int> TypeList = new List<int>();

	private int CurrDisplayIndex;

	private TutorialItemData? ItemData;

	private List<int>? PageIds;

	private EExclusiveTutorialType ExclusiveType;

	private int RefreshTargetTutorialId = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIDynScrollViewComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIHorizontalLayout)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIButtonComponent)),
			(15, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(14, new Action(OnClickBtnLast)),
			(15, new Action(OnClickBtnNext))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RedDotNewTutorial, OnTutortialRedUpdate);
		EventSystem.Instance.Add(EEventName.OnTutorialUpdate, (Action)OnTutorialUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RedDotNewTutorial, (Delegate)new Action<int>(OnTutortialRedUpdate));
		EventSystem.Instance.Remove(EEventName.OnTutorialUpdate, (Action)OnTutorialUpdate);
	}

	private void SearchResult(string content)
	{
		(List<TutorialItemData> ItemData, bool HasTutorial) tuple = TutorialModel.Instance.MakeSearchList(content, CurrentSelectType, ExclusiveType);
		var (list, _) = tuple;
		GetItem(5).SetUIActive(list.Count == 0);
		if (list.Count == 0)
		{
			HideDetaildView();
		}
		if (!tuple.HasTutorial && CurrentSelectType != ETutorialType.All)
		{
			HideDetaildView();
		}
		ItemScrollView.RefreshByData(list.ToArray());
	}

	private void ResetSearch()
	{
		OnTypeToggleSelected((int)CurrentSelectType.Value);
		GetItem(4).SetUIActive(true);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ExclusiveType = ((OpenParam as ITutorialViewParam)?.ExclusiveType).GetValueOrDefault();
		TutorialModel.Instance.CurrentExclusiveType = ExclusiveType;
		GetItem(3).SetUIActive(false);
		foreach (int value in Enum.GetValues(typeof(ETutorialType)))
		{
			if (!double.IsNaN(value) && value != 6)
			{
				TypeList.Add(value);
			}
		}
		if (ExclusiveType != EExclusiveTutorialType.None)
		{
			TypeList.Clear();
			TypeList.Add(0);
			EventSystem.Instance.Emit(EEventName.RedDotNewTutorialType, ETutorialType.All);
		}
		SearchComponent = new CommonSearchComponent(GetItem(1), SearchResult, ResetSearch);
		CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(ProxyCreate, OnTypeToggleSelected, GetCommonData);
		TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(GetItem(0), data, OnCloseClick);
		PageDotLayout = new GenericLayoutNew<TutorialPageItem>((UUILayoutBase)(object)GetHorizontalLayout(12), InitDetail, GetItem(13));
		HideDetaildView();
	}

	private ILayoutItem<TutorialPageItem> InitDetail(object data, UUIItem UUIItem, int index)
	{
		TutorialPageItem tutorialPageItem = null;
		tutorialPageItem = new TutorialPageItem(UUIItem);
		tutorialPageItem.Init();
		tutorialPageItem.UpdateShow(isShow: false);
		return new LayoutItem<TutorialPageItem>
		{
			Key = index,
			Value = tutorialPageItem
		};
	}

	private CommonTabItem ProxyCreate(UUIItem? UUIItem, int? index)
	{
		return new CommonTabItem();
	}

	private void OnTypeToggleSelected(int index)
	{
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected Obj, but got Unknown
		int num = TypeList[index];
		CurrentSelectType = (ETutorialType)num;
		SearchComponent.ResetSearch(isFire: true);
		List<TutorialItemData> unlockedTutorialDataByType = TutorialModel.Instance.GetUnlockedTutorialDataByType((ETutorialType)num, ExclusiveType);
		int selectItemIndex = -1;
		if (RefreshTargetTutorialId > -1)
		{
			selectItemIndex = unlockedTutorialDataByType.FindIndex((TutorialItemData x) => x.SavedData?.TutorialId == RefreshTargetTutorialId);
			RefreshTargetTutorialId = -1;
			if (selectItemIndex > -1)
			{
				unlockedTutorialDataByType[selectItemIndex].Selected = true;
			}
			else
			{
				unlockedTutorialDataByType[0].Selected = true;
			}
		}
		else if (unlockedTutorialDataByType.Count > 0)
		{
			unlockedTutorialDataByType[0].Selected = true;
		}
		ItemScrollView.RefreshByData(unlockedTutorialDataByType.ToArray());
		if (unlockedTutorialDataByType.Count == 0)
		{
			HideDetaildView();
		}
		else if (selectItemIndex > -1)
		{
			TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				ItemScrollView?.ScrollToItemIndex(selectItemIndex);
			}), (Stat)null, (string)null);
		}
		GetItem(5).SetUIActive(unlockedTutorialDataByType.Count == 0);
		SearchComponent.SetActive(unlockedTutorialDataByType.Count > 0);
		UiViewSequence.PlaySequence("Switch");
		((ULGUIBehaviour)GetUIDynScrollViewComponent(2)).RootUIComp.Get().SetUIActive(unlockedTutorialDataByType.Count > 0);
	}

	[AsyncStateMachine(typeof(_003CRefreshItemDetailWhenNeed_003Ed__24))]
	public UniTask RefreshItemDetailWhenNeed(int selectItemIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshItemDetailWhenNeed_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.selectItemIndex = selectItemIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshItemDetailWhenNeed_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HideDetaildView()
	{
		GetItem(4).SetUIActive(false);
		ItemData = null;
	}

	private CommonTabData GetCommonData(int index)
	{
		string? tutorialTypeIconPath = TutorialUtils.GetTutorialTypeIconPath((ETutorialType)TypeList[index]);
		string tutorialTypeTxt = TutorialUtils.GetTutorialTypeTxt((ETutorialType)TypeList[index]);
		return new CommonTabData(tutorialTypeIconPath, new CommonTabTitleData(tutorialTypeTxt));
	}

	protected override void OnBeforeShow()
	{
		int count = TypeList.Count;
		List<CommonTabItemData> list = TabComponent.CreateTabItemDataByLength(count);
		for (int i = 0; i < count; i++)
		{
			int num = TypeList[i];
			if (num == 0)
			{
				list[i].RedDotName = ERedDotName.TutorialTypeNew;
				list[i].RedDotUid = num;
			}
		}
		TabComponent.RefreshTabItem(list, AfterRefreshTabItem);
	}

	private void AfterRefreshTabItem()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (OpenParam != null)
		{
			int valueOrDefault = ((OpenParam as ITutorialViewParam)?.TutorialId).GetValueOrDefault();
			TutorialSaveData savedDataById = TutorialModel.Instance.GetSavedDataById(valueOrDefault);
			if (savedDataById != null && savedDataById.TutorialData.HasValue && !savedDataById.IsExcludedFromWiki)
			{
				GuideTutorial value = savedDataById.TutorialData.Value;
				int tutorialType = value.TutorialType;
				RefreshTargetTutorialId = valueOrDefault;
				TabComponent.SelectToggleByIndex(tutorialType);
				RefreshTargetTutorialId = -1;
			}
			else
			{
				TabComponent.SelectToggleByIndex(0);
			}
		}
		else
		{
			TabComponent.SelectToggleByIndex(0);
		}
	}

	protected override void OnAfterHide()
	{
		ItemScrollView.ClearChildren();
		HideDetaildView();
		NowSelectedToggle = null;
	}

	protected override void OnBeforeDestroy()
	{
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
		if (PageDotLayout != null)
		{
			PageDotLayout.ClearChildren();
			PageDotLayout = null;
		}
		SearchComponent?.Destroy();
		ItemScrollView?.ClearChildren();
		ItemScrollView = null;
		TypeList.Clear();
		if (IsOpenedByGuide)
		{
			GuideModel.Instance?.ClipTipState();
			GuideModel.Instance?.RemoveCurrentTutorialInfo();
			GuideModel.Instance?.TryShowTutorial();
			IsOpenedByGuide = false;
		}
		TutorialController.Instance.TryOpenAwardUiViewPending();
		TutorialModel.Instance.CurrentExclusiveType = EExclusiveTutorialType.None;
	}

	private TutorialDataItem OnCreateTutorialItemView(TutorialItemData data, UUIItem UUIItem, int index)
	{
		TutorialDataItem tutorialDataItem = new TutorialDataItem();
		tutorialDataItem.InitData(data);
		tutorialDataItem.SetOnToggleSelected(OnItemToggleSelected);
		return tutorialDataItem;
	}

	private void OnTutorialUpdate()
	{
		List<TutorialItemData> unlockedTutorialDataByType = TutorialModel.Instance.GetUnlockedTutorialDataByType(CurrentSelectType.Value, ExclusiveType);
		for (int i = 0; i < unlockedTutorialDataByType.Count; i++)
		{
			unlockedTutorialDataByType[i].Selected = i == 0;
		}
		ItemScrollView.RefreshByData(unlockedTutorialDataByType.ToArray());
	}

	private void OnTutortialRedUpdate(int i)
	{
		TutorialDataItem[] scrollItemItems = ItemScrollView.GetScrollItemItems();
		for (int j = 0; j < scrollItemItems.Length; j++)
		{
			scrollItemItems[j].RefreshRed();
		}
	}

	private void OnItemToggleSelected(TutorialItemData itemData, UUIExtendToggle toggle)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (NowSelectedToggle != toggle)
		{
			UUIExtendToggle? nowSelectedToggle = NowSelectedToggle;
			if (nowSelectedToggle != null)
			{
				nowSelectedToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			NowSelectedToggle = toggle;
		}
		GetItem(5).SetUIActive(false);
		UpdateView(itemData);
	}

	private void UpdateView(TutorialItemData itemData)
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		GetItem(4).SetUIActive(true);
		if (ItemData != itemData)
		{
			UiViewSequence.PlaySequence("SwitchPage");
		}
		if (ItemData != null)
		{
			ItemData.Selected = false;
		}
		ItemData = itemData;
		ItemData.Selected = true;
		CurrDisplayIndex = 0;
		if (ItemData.SavedData.HasRedDot)
		{
			TutorialController.Instance.RemoveRedDotTutorialId(ItemData.SavedData.TutorialId);
		}
		int[] guideTutorialPageIds = GuideConfig.Instance.GetGuideTutorialPageIds(ItemData.SavedData.TutorialId);
		PageIds = new List<int>(guideTutorialPageIds);
		if (guideTutorialPageIds.Length <= 1)
		{
			((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)GetButton(15)).RootUIComp.Get().SetUIActive(false);
			GetItem(11).SetUIActive(false);
		}
		else
		{
			((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(true);
			((ULGUIBehaviour)GetButton(15)).RootUIComp.Get().SetUIActive(true);
			GetItem(11).SetUIActive(true);
			PageDotLayout.RebuildLayoutByDataNew(PageIds);
		}
		RefreshPageView(CurrDisplayIndex);
	}

	private void RefreshPageView(int index)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		if (PageIds.Count > 1)
		{
			PageDotLayout.GetLayoutItemByIndex(CurrDisplayIndex).UpdateShow(isShow: false);
			PageDotLayout.GetLayoutItemByIndex(index).UpdateShow(isShow: true);
		}
		CurrDisplayIndex = index;
		Nullable guideTutorialPage = GuideConfig.Instance.GetGuideTutorialPage(PageIds[index]);
		GuideTutorialPage value = guideTutorialPage.Value;
		if (!string.IsNullOrEmpty(value.Pic))
		{
			UUITexture texture = GetTexture(6);
			value = guideTutorialPage.Value;
			SetTextureByPath(value.Pic, texture);
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(7);
		value = guideTutorialPage.Value;
		instance.SetLocalTextNew(text, value.Title);
		value = guideTutorialPage.Value;
		if (StringUtils.IsEmpty(value.SubTitle))
		{
			GetItem(8).SetUIActive(false);
		}
		else
		{
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(9);
			value = guideTutorialPage.Value;
			instance2.SetLocalTextNew(text2, value.SubTitle);
			GetItem(8).SetUIActive(true);
		}
		if (PageIds.Count > 1)
		{
			((UUISelectableComponent)GetButton(14)).SetSelfInteractive(CurrDisplayIndex > 0);
			((UUISelectableComponent)GetButton(15)).SetSelfInteractive(CurrDisplayIndex < PageIds.Count - 1);
		}
		value = guideTutorialPage.Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Content, (string)null);
		localTextNew = localTextNew.Replace("/n", "");
		GetText(10).SetText(localTextNew, true);
	}

	private void OnClickBtnLast()
	{
		if (CurrDisplayIndex > 0)
		{
			UiViewSequence.PlaySequence("SwitchLeft");
			RefreshPageView(CurrDisplayIndex - 1);
		}
	}

	private void OnClickBtnNext()
	{
		if (CurrDisplayIndex < PageIds.Count - 1)
		{
			UiViewSequence.PlaySequence("SwitchRight");
			RefreshPageView(CurrDisplayIndex + 1);
		}
	}

	private void OnCloseClick()
	{
		CloseMe();
	}
}
