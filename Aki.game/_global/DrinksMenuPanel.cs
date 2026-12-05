using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DrinksMenuPanel : UiPanelBase
{
	private static class EDefine
	{
		public const int Title = 0;

		public const int ScrollDrink = 1;

		public const int ContentDrink = 2;

		public const int ItemDrink = 3;

		public const int ScrollBatching = 4;

		public const int ContentBatching = 5;

		public const int ItemBatching = 6;

		public const int BtnConfirm = 7;

		public const int TxtConfirm = 8;
	}

	protected GenericScrollViewNew<DrinksMenuFlavorItem, int>? FlavorScroll;

	protected int CurrentSelectedDrinks;

	protected GenericScrollViewNew<DrinksMenuOrnamentItem, int>? OrnamentScroll;

	protected HashSet<int> CurrentSelectedBatching = new HashSet<int>();

	protected int CurrentSelectedOrnament;

	protected List<int> OrnamentList = new List<int>();

	protected List<int> DrinksList = new List<int>();

	protected List<int> BatchingList = new List<int>();

	protected string BatchingKey = "";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIVerticalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIScrollViewWithScrollbarComponent)),
			(5, typeof(UUIGridLayout)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(OnClickedConfirm)) };
	}

	protected override void OnStart()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		FlavorScroll = new GenericScrollViewNew<DrinksMenuFlavorItem, int>(GetScrollViewWithScrollbar(1), CreateDrinksItem);
		OrnamentScroll = new GenericScrollViewNew<DrinksMenuOrnamentItem, int>(GetScrollViewWithScrollbar(4), CreateOrnamentItem);
		OrnamentList.Clear();
		foreach (DrinksOrnament item in DrinksConfig.Instance.GetAllOrnament())
		{
			DrinksOrnament current = item;
			OrnamentList.Add(current.Id);
		}
		OrnamentList.Sort((int a, int b) => a - b);
		OrnamentScroll.RefreshByData(OrnamentList);
	}

	public void SetRaycastOnStepEnd()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetRaycastTarget(false);
		}
	}

	public void UpdateOnStepStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetRaycastTarget(true);
		}
		EDrinksPlayStep curStep = DrinksModel.Instance.GetCurStep();
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		if (scrollViewWithScrollbar != null)
		{
			((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().SetUIActive(curStep != EDrinksPlayStep.Ornament);
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = GetScrollViewWithScrollbar(4);
		if (scrollViewWithScrollbar2 != null)
		{
			((ULGUIBehaviour)scrollViewWithScrollbar2).RootUIComp.Get().SetUIActive(curStep == EDrinksPlayStep.Ornament);
		}
		Nullable stepConfig = DrinksConfig.Instance.GetStepConfig(curStep);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(8);
		DrinksStepConfig value = stepConfig.Value;
		instance.SetLocalTextNew(text, value.MenuButtonTxt);
		switch (curStep)
		{
		case EDrinksPlayStep.Ornament:
			CurrentSelectedOrnament = 0;
			OrnamentScroll?.RefreshByData(OrnamentList, () =>
			{
				OrnamentScroll?.ScrollToTop(0);
			}, playGridAnim: true);
			break;
		case EDrinksPlayStep.Batching:
		{
			DrinksResultInfo currentPlayData2 = DrinksModel.Instance.GetCurrentPlayData();
			CurrentSelectedBatching.Clear();
			if (currentPlayData2.Batching != null)
			{
				foreach (int item in currentPlayData2.Batching)
				{
					CurrentSelectedBatching.Add(item);
				}
			}
			RefreshFlavor(curStep);
			break;
		}
		default:
		{
			DrinksResultInfo currentPlayData = DrinksModel.Instance.GetCurrentPlayData();
			CurrentSelectedDrinks = ((curStep == EDrinksPlayStep.Drink1) ? currentPlayData.DrinkBase[0] : currentPlayData.DrinkBase[1]);
			RefreshFlavor(curStep);
			break;
		}
		}
		if (curStep == EDrinksPlayStep.Batching)
		{
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(0);
			value = stepConfig.Value;
			instance2.SetLocalTextNew(text2, value.MenuTitle, new _003C_003Ez__ReadOnlySingleElementList<object>(CurrentSelectedBatching.Count));
			value = stepConfig.Value;
			BatchingKey = value.MenuTitle;
		}
		else
		{
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text3 = GetText(0);
			value = stepConfig.Value;
			instance3.SetLocalTextNew(text3, value.MenuTitle);
		}
		bool flag = curStep == EDrinksPlayStep.Ornament || curStep == EDrinksPlayStep.Batching;
		bool flag2 = !flag && CurrentSelectedDrinks != 0;
		UUIButtonComponent? button2 = GetButton(7);
		if (button2 != null)
		{
			((UUISelectableComponent)button2).SetSelfInteractive(flag | flag2);
		}
		if (curStep == EDrinksPlayStep.Batching)
		{
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "MakeDrinkBatchingShow");
		}
		if (curStep == EDrinksPlayStep.Ornament)
		{
			EventSystem.Instance.Emit(EEventName.NotifyGuideBreakFocus);
		}
	}

	public void RefreshFlavor(EDrinksPlayStep step)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (step == EDrinksPlayStep.Batching)
		{
			if (BatchingList.Count == 0)
			{
				foreach (DrinksBatching item in DrinksConfig.Instance.GetAllBatching())
				{
					DrinksBatching current = item;
					BatchingList.Add(current.Id);
				}
			}
			FlavorScroll.RefreshByData(BatchingList, () =>
			{
				if (CurrentSelectedBatching.Count > 0)
				{
					int num = 0;
					using (HashSet<int>.Enumerator enumerator3 = CurrentSelectedBatching.GetEnumerator())
					{
						if (enumerator3.MoveNext())
						{
							num = enumerator3.Current;
						}
					}
					foreach (DrinksMenuFlavorItem scrollItem in FlavorScroll.GetScrollItemList())
					{
						if (scrollItem.Id == num)
						{
							FlavorScroll?.ScrollTo(scrollItem.GetRootItem());
							break;
						}
					}
				}
				else
				{
					FlavorScroll?.ScrollToTop(0);
				}
				UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
			}, playGridAnim: true);
			return;
		}
		IReadOnlyList<DrinksDrinkBase> allDrinkBase = DrinksConfig.Instance.GetAllDrinkBase();
		if (DrinksList.Count == 0)
		{
			foreach (DrinksDrinkBase item2 in allDrinkBase)
			{
				DrinksDrinkBase current2 = item2;
				if (current2.QTENum == 1)
				{
					DrinksList.Add(current2.Id);
				}
			}
		}
		FlavorScroll.RefreshByData(DrinksList, () =>
		{
			if (CurrentSelectedDrinks != 0)
			{
				foreach (DrinksMenuFlavorItem scrollItem2 in FlavorScroll.GetScrollItemList())
				{
					if (scrollItem2.Id == CurrentSelectedDrinks)
					{
						FlavorScroll?.ScrollTo(scrollItem2.GetRootItem());
						break;
					}
				}
			}
			else
			{
				FlavorScroll?.ScrollToTop(0);
			}
			UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
		}, playGridAnim: true);
	}

	private DrinksMenuFlavorItem CreateDrinksItem()
	{
		return new DrinksMenuFlavorItem
		{
			IsSelectOnCb = GetToggleStateSelected,
			IsEnableCb = GetIsToggleEnable,
			OnToggleStateChangeFunction = OnToggleStateChange
		};
	}

	private DrinksMenuOrnamentItem CreateOrnamentItem()
	{
		return new DrinksMenuOrnamentItem
		{
			IsSelectOnCb = GetToggleStateSelected,
			OnToggleStateChangeFunction = OnOrnamentToggleStateChange
		};
	}

	private bool GetToggleStateSelected(int id)
	{
		switch (DrinksModel.Instance.GetCurStep())
		{
		case EDrinksPlayStep.Drink1:
		case EDrinksPlayStep.Drink2:
			return CurrentSelectedDrinks == id;
		case EDrinksPlayStep.Ornament:
			return CurrentSelectedOrnament == id;
		default:
			return CurrentSelectedBatching.Contains(id);
		}
	}

	private bool GetIsToggleEnable(int id)
	{
		if (DrinksModel.Instance.GetCurStep() != EDrinksPlayStep.Batching)
		{
			return true;
		}
		if (CurrentSelectedBatching.Count < 2)
		{
			return true;
		}
		return CurrentSelectedBatching.Contains(id);
	}

	private void OnToggleStateChange(UUIExtendToggle toggle, UUIButtonComponent reduceButton, int id, bool isSelected)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		EDrinksPlayStep curStep = DrinksModel.Instance.GetCurStep();
		if (curStep == EDrinksPlayStep.Drink1 || curStep == EDrinksPlayStep.Drink2)
		{
			CurrentSelectedDrinks = (isSelected ? id : 0);
			UUIButtonComponent? button = GetButton(7);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(CurrentSelectedDrinks != 0);
			}
			DrinksModel.Instance.UpdateDrinkBase(CurrentSelectedDrinks);
			FlavorScroll.RefreshByData(DrinksList);
			return;
		}
		if (isSelected && CurrentSelectedBatching.Count >= 2)
		{
			toggle.SetToggleState((EToggleState)0, false, false, false);
			((ULGUIBehaviour)reduceButton).RootUIComp.Get().SetUIActive(false);
			return;
		}
		if (isSelected)
		{
			if (CurrentSelectedBatching.Count >= 2)
			{
				Log.Instance.Error((ELogModule)323, (ELogAuthor)78, "CurrentSelectedBatching Size Error", default(ReadOnlySpan<(string, object)>));
				return;
			}
			CurrentSelectedBatching.Add(id);
		}
		else
		{
			if (!CurrentSelectedBatching.Contains(id))
			{
				Log.Instance.Error((ELogModule)323, (ELogAuthor)78, "CurrentSelectedBatching includes Error", new ReadOnlySpan<(string, object)>(("id", (object)id)));
				return;
			}
			CurrentSelectedBatching.Remove(id);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), BatchingKey, new _003C_003Ez__ReadOnlySingleElementList<object>(CurrentSelectedBatching.Count));
		FlavorScroll.RefreshByData(BatchingList);
		DrinksModel.Instance.UpdateBatching(CurrentSelectedBatching);
	}

	private void OnOrnamentToggleStateChange(int id)
	{
		CurrentSelectedOrnament = id;
		OrnamentScroll?.RefreshByData(OrnamentList);
		DrinksModel.Instance.UpdateOrnament(CurrentSelectedOrnament);
	}

	private void OnClickedConfirm()
	{
		EDrinksPlayStep? eDrinksPlayStep = DrinksModel.Instance?.GetCurStep();
		if (eDrinksPlayStep == EDrinksPlayStep.Ornament)
		{
			DrinksModel.Instance.UpdateOrnament(CurrentSelectedOrnament, isEnd: true);
		}
		else if (eDrinksPlayStep == EDrinksPlayStep.Batching)
		{
			if (CurrentSelectedBatching.Count > 2)
			{
				Log.Instance.Error((ELogModule)323, (ELogAuthor)78, "Batching Select Size Error", new ReadOnlySpan<(string, object)>(("set", (object)CurrentSelectedBatching)));
				return;
			}
			if (CurrentSelectedBatching.Count > 0)
			{
				UiLayer.Instance.SetShowMaskLayer(EUiViewName.DrinksGameplayView, show: true);
			}
			DrinksModel.Instance.UpdateBatching(CurrentSelectedBatching, isEnd: true);
		}
		else if (CurrentSelectedDrinks != 0)
		{
			UiLayer.Instance.SetShowMaskLayer(EUiViewName.DrinksGameplayView, show: true);
			DrinksModel.Instance.UpdateDrinkBase(CurrentSelectedDrinks, isEnd: true);
		}
	}

	public UUIItem? GuideGetOrnamentItem(int id)
	{
		int index = OrnamentList.IndexOf(id);
		UUIItem val = OrnamentScroll?.GetItemByIndex(index);
		if (val == null)
		{
			return null;
		}
		OrnamentScroll?.LateScrollTo(val);
		return val;
	}
}
