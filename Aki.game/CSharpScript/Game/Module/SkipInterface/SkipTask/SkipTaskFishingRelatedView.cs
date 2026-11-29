using System;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskFishingRelatedView : global::SkipTask
{
	private enum EFishingViewDefine
	{
		Quest = 1,
		HandBook,
		TechView,
		WareHouse,
		ShopBuy,
		ShopSell
	}

	private const int DEFAULT_PORT_ID = 1;

	private readonly Action OpenQuestView;

	private readonly Action OpenHandBookView;

	private readonly Action OpenDockyardView;

	private readonly Action OpenShopShopBuyView;

	private readonly Action OpenShopSellView;

	protected override void OnRun(params object?[] data)
	{
		string s = (string)data[0];
		string param1 = (string)data[1];
		string param2 = (string)data[2];
		switch (int.Parse(s))
		{
		case 1:
			OpenViewInMainViewAndSailing(OpenQuestView);
			break;
		case 2:
			OpenViewInMainViewAndSailing(OpenHandBookView);
			break;
		case 3:
			OpenViewInMainView(() =>
			{
				if (!CheckViewExistAndReset(EUiViewName.FishingTechRootView))
				{
					int type = int.Parse(param1);
					int nodeId = int.Parse(param2);
					FishingTechOpenParam param3 = new FishingTechOpenParam
					{
						Type = type,
						NodeId = nodeId
					};
					UiManager.Instance.OpenView(EUiViewName.FishingTechRootView, param3);
				}
			});
			break;
		case 4:
			OpenViewInMainViewAndSailing(OpenDockyardView);
			break;
		case 5:
			OpenViewInMainView(OpenShopShopBuyView);
			break;
		case 6:
			OpenViewInMainView(OpenShopSellView);
			break;
		}
		Finish();
	}

	protected bool CheckMainViewOpen()
	{
		return UiManager.Instance.GetViewByName(EUiViewName.FishingDockView) != null;
	}

	protected bool CheckIsInSailing()
	{
		return FishingModel.Instance.GetShipData()?.IsShipDriving() ?? false;
	}

	protected void SkipToMap()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int num = FishingModel.Instance.GetShipData().GetLastPortId();
		if (num <= 0)
		{
			num = 1;
		}
		FishingPort fishingPortConfig = FishingConfig.Instance.GetFishingPortConfig(num);
		WorldMapViewOpenParams data = new WorldMapViewOpenParams
		{
			MarkId = fishingPortConfig.MarkId,
			MarkType = EMarkType.FishingDock
		};
		WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
	}

	private void OpenViewInMainView(Action openViewFunc)
	{
		if (CheckMainViewOpen())
		{
			openViewFunc();
		}
		else
		{
			SkipToMap();
		}
	}

	private void OpenViewInMainViewAndSailing(Action openViewFunc)
	{
		if (CheckMainViewOpen() || CheckIsInSailing())
		{
			openViewFunc();
		}
		else
		{
			SkipToMap();
		}
	}

	private bool CheckViewExistAndReset(EUiViewName viewName)
	{
		if (UiManager.Instance.IsViewOpen(viewName))
		{
			return true;
		}
		if (UiManager.Instance.GetViewByName(viewName) != null)
		{
			UiManager.Instance.NormalResetToView(viewName);
			return true;
		}
		return false;
	}

	public SkipTaskFishingRelatedView()
	{
		OpenQuestView = () =>
		{
			if (!CheckViewExistAndReset(EUiViewName.FishingQuestView))
			{
				UiManager.Instance.OpenView(EUiViewName.FishingQuestView);
			}
		};
		OpenHandBookView = () =>
		{
			if (!CheckViewExistAndReset(EUiViewName.FishingHandBookView))
			{
				UiManager.Instance.OpenView(EUiViewName.FishingHandBookView);
			}
		};
		OpenDockyardView = () =>
		{
			if (!CheckViewExistAndReset(EUiViewName.DockyardView))
			{
				FishingController.Instance.OpenDockyardView();
			}
		};
		OpenShopShopBuyView = () =>
		{
			if (!CheckViewExistAndReset(EUiViewName.DockyardShopMainView))
			{
				FishingController.Instance.OpenDockyardShopView(EDockyardShopTabType.Buy);
			}
		};
		OpenShopSellView = () =>
		{
			if (!CheckViewExistAndReset(EUiViewName.DockyardShopMainView))
			{
				FishingController.Instance.OpenDockyardShopView(EDockyardShopTabType.Sell);
			}
		};
	}
}
