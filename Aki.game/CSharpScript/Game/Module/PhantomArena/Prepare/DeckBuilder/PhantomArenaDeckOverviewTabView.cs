using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class PhantomArenaDeckOverviewTabView : PhantomArenaChildViewBase
{
	private static class EComponents
	{
		public const int DeckLoopScrollView = 0;

		public const int DeckItem = 1;

		public const int DeleteBtn = 2;

		public const int EditDeckBtn = 3;

		public const int ConfirmBtn = 4;

		public const int ItemDeletePanel = 5;

		public const int ItemSaveTip = 6;

		public const int TextButton = 7;
	}

	private LoopScrollView<PhantomArenaDeckOverviewItem, DeckInfo>? DeckLoopScroll;

	public new IPhantomArenaDeckOverviewTabViewModel ViewModel
	{
		get
		{
			return base.ViewModel as IPhantomArenaDeckOverviewTabViewModel;
		}
		set
		{
			base.ViewModel = value;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnDeleteBtnClick)),
			(3, new Action(OnEditDeckBtnClick)),
			(4, new Action(OnConfirmBtnClick))
		};
	}

	protected override void OnStart()
	{
		base.OnStart();
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		DeckLoopScroll = new LoopScrollView<PhantomArenaDeckOverviewItem, DeckInfo>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateDeckItem, isAsync: true);
	}

	protected override void OnBeforeShow()
	{
		ViewModel.SetViewTitle("PhantomArenaDeckOverviewTabView_Name");
		int obj = (PhantomArenaModel.Instance.IsNewPhantomArenaActivity(ActivityId) ? 481 : 336);
		ViewModel.SetViewHelpId(obj);
		ViewModel.SetViewHelpBtnActive(obj: true);
		ViewModel.SetViewIcon("SP_IconSoundRemnantArena3");
		ViewModel?.HideRoleTexture(obj: true);
		RefreshDeckInfoLayout();
		RefreshButtonAndTip();
		if (ViewModel != null)
		{
			ViewModel.SetOverrideCloseFunc(OnCloseBtnClick);
		}
	}

	protected void RefreshDeckInfoLayout()
	{
		DeckLoopScroll.RefreshByData(ViewModel.EditableDeckList, keepContentPosition: false, () =>
		{
			DeckLoopScroll.ScrollToGridIndex(ViewModel.SelectedDeckIndex, playGridAnim: false);
			DeckLoopScroll.SelectGridProxy(ViewModel.SelectedDeckIndex);
		});
	}

	protected void RefreshButtonAndTip()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ViewModel?.RecommendDeck != null;
		UUIItem val = ((ULGUIBehaviour)GetButton(4)).RootUIComp.Get();
		IPhantomArenaDeckOverviewTabViewModel viewModel = ViewModel;
		val.SetUIActive(viewModel != null && viewModel.CanShowSelectBtnInDeckOverviewTabView && !flag);
		string textStringId = (flag ? "PhantomBattle_1140" : "PrefabTextItem_1635688567_Text");
		LguiUtil.Instance.SetLocalTextNew(GetText(7), textStringId);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
	}

	protected void SelectDeckByIndex(int index)
	{
		if (index >= 0 && index < ViewModel.EditableDeckList.Count)
		{
			ViewModel.SelectedDeckIndex = index;
			DeckLoopScroll.SelectGridProxy(index);
		}
	}

	private PhantomArenaDeckOverviewItem CreateDeckItem()
	{
		return new PhantomArenaDeckOverviewItem
		{
			OnToggleSelect = OnItemToggleSelect,
			ActivityId = ActivityId
		};
	}

	private void OnItemToggleSelect(int gridIndex)
	{
		SelectDeckByIndex(gridIndex);
	}

	private void OnDeleteBtnClick()
	{
		DeckInfo selectedDeck = ViewModel.EditableDeckList[ViewModel.SelectedDeckIndex];
		if (selectedDeck.GetDeckServerId() < 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomBattle_1070");
		}
		else
		{
			if (ViewModel == null)
			{
				return;
			}
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomArenaDeleteDeckConfirm);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				int deckServerId = selectedDeck.GetDeckServerId();
				PhantomArenaController.Instance.CardGroupDeleteRequest(deckServerId, ActivityId, (int deleteIndex) =>
				{
					int usedDeckIndex = ViewModel.UsedDeckIndex;
					if (usedDeckIndex >= 0)
					{
						if (usedDeckIndex == deleteIndex)
						{
							ViewModel.UsedDeckIndex = -1;
						}
						else if (usedDeckIndex > deleteIndex)
						{
							ViewModel.UsedDeckIndex--;
						}
					}
					ViewModel?.UpdateEditableDeckList();
					RefreshDeckInfoLayout();
					ViewModel.ReportDeckDelete(selectedDeck);
				});
			};
			bool isNew = PhantomArenaModel.Instance.IsNewPhantomArenaActivity(ActivityId);
			PhantomArenaController.Instance.OpenPhantomArenaConfirmBoxView(confirmBoxDataNew, isNew);
		}
	}

	private void OnEditDeckBtnClick()
	{
		if (ViewModel?.RecommendDeck != null)
		{
			SaveRecommendDeck(ViewModel.RecommendDeck);
			return;
		}
		EPhantomArenaChildViewName viewName = (PhantomArenaModel.Instance.IsNewPhantomArenaActivity(ActivityId) ? EPhantomArenaChildViewName.PhantomArenaNewDeckBuilderTabView : EPhantomArenaChildViewName.PhantomArenaDeckBuilderTabView);
		DeckInfo deckInfo = ViewModel.EditableDeckList[ViewModel.SelectedDeckIndex];
		if (deckInfo == null)
		{
			DeckInfo deckInfo2 = ViewModel?.CreateEmptyTempDeck();
			if (deckInfo2 != null)
			{
				ViewModel?.StartEditDeck(deckInfo2);
				OpenChildView(viewName);
			}
		}
		else
		{
			DeckInfo deckInfo3 = ViewModel?.CreateTempDeckFromDeck(deckInfo);
			if (deckInfo3 != null)
			{
				ViewModel?.StartEditDeck(deckInfo3);
				OpenChildView(viewName);
			}
		}
	}

	private void SaveRecommendDeck(DeckInfo deckInfo)
	{
		DeckInfo deckInfo2 = ViewModel.EditableDeckList[ViewModel.SelectedDeckIndex];
		int deckServerId = deckInfo2.GetDeckServerId();
		if (deckServerId >= 0)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomArenaRecommendOverrideOriginal);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				SaveDeckInternal(deckInfo, deckServerId);
			};
			bool isNew = PhantomArenaModel.Instance.IsNewPhantomArenaActivity(ActivityId);
			PhantomArenaController.Instance.OpenPhantomArenaConfirmBoxView(confirmBoxDataNew, isNew);
		}
		else
		{
			SaveDeckInternal(deckInfo, deckServerId);
		}
	}

	private void SaveDeckInternal(DeckInfo deckInfo, int deckServerId)
	{
		Action callback = () =>
		{
			ViewModel?.UpdateEditableDeckList();
			ViewModel.RecommendDeck = null;
			RefreshDeckInfoLayout();
			RefreshButtonAndTip();
		};
		if (deckServerId < 0)
		{
			PhantomArenaController.Instance.CardGroupAddRequest(deckInfo.GetName(), deckInfo.CoverToCardIdList().ToArray(), ActivityId, (int _) =>
			{
				callback();
				if (deckInfo != null)
				{
					ViewModel.ReportDeckCreate(deckInfo);
				}
			});
			return;
		}
		List<int> list = deckInfo.CoverToCardIdList();
		PhantomArenaController.Instance.CardGroupUpdateRequest(deckServerId, list.ToArray(), ActivityId, (int _) =>
		{
			callback();
			if (deckInfo != null)
			{
				ViewModel.ReportDeckCover(deckInfo);
			}
		});
	}

	private void OnConfirmBtnClick()
	{
		DeckInfo deckInfo = ViewModel.EditableDeckList[ViewModel.SelectedDeckIndex];
		if (deckInfo.GetDeckServerId() < 0 || deckInfo.GetTotalCardCount() <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomBattle_1069");
			return;
		}
		ViewModel.DeckSelectedConfirmFlag = true;
		ViewModel.UsedDeckIndex = ViewModel.SelectedDeckIndex;
		CloseMe();
	}

	private void OnCloseBtnClick()
	{
		ViewModel.RecommendDeck = null;
		BackToLastView();
		ViewModel.ResetOverrideCloseFunc();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "FirstDeck")
		{
			UUIItem val = DeckLoopScroll?.GetGridByDisplayIndex(0);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
