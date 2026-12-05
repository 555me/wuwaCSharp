using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using UnrealEngine;

public class RouletteMainViewProxy : RouletteMainViewProxyBase
{
	private RouletteComponentMainExplore? RouletteComponentExplore;

	private RouletteComponentMainFunction? RouletteComponentFunction;

	protected override RouletteComponentMain OnGetRouletteComponent()
	{
		if (RouletteType == ERouletteType.Explore)
		{
			if (RouletteComponentExplore == null)
			{
				RouletteComponentExplore = new RouletteComponentMainExplore();
				RouletteComponentExplore.RegisterViewProxy(this);
				RouletteComponentExplore.SetRootActor(((UActorComponent)View.RouletteUiItem).GetOwner());
			}
			return RouletteComponentExplore;
		}
		if (RouletteComponentFunction == null)
		{
			RouletteComponentFunction = new RouletteComponentMainFunction();
			RouletteComponentFunction.RegisterViewProxy(this);
			RouletteComponentFunction.SetRootActor(((UActorComponent)View.RouletteUiItem).GetOwner());
		}
		return RouletteComponentFunction;
	}

	protected override bool OnCanOpenView()
	{
		if (Info.Instance.IsInGamepad())
		{
			if (!RouletteModel.Instance.IsExploreRouletteOpen(checkTips: true))
			{
				return RouletteModel.Instance.IsFunctionRouletteOpen();
			}
			return true;
		}
		return RouletteModel.Instance.GetRouletteActionOpenConfig(ActionType) switch
		{
			ERouletteType.Explore => RouletteModel.Instance.IsExploreRouletteOpen(checkTips: true), 
			ERouletteType.Function => RouletteModel.Instance.IsFunctionRouletteOpen(), 
			_ => true, 
		};
	}

	protected override ERouletteType OnGetRouletteType()
	{
		ERouletteType rouletteActionOpenConfig = RouletteModel.Instance.GetRouletteActionOpenConfig(ActionType);
		bool flag = RouletteModel.Instance.IsExploreRouletteOpen();
		bool flag2 = RouletteModel.Instance.IsFunctionRouletteOpen();
		if (rouletteActionOpenConfig == ERouletteType.Function && !flag2)
		{
			return ERouletteType.Explore;
		}
		if (rouletteActionOpenConfig == ERouletteType.Explore && !flag)
		{
			return ERouletteType.Function;
		}
		return rouletteActionOpenConfig;
	}

	protected override bool OnGetCanSwitchType()
	{
		bool flag = RouletteModel.Instance.IsExploreRouletteOpen();
		bool flag2 = RouletteModel.Instance.IsFunctionRouletteOpen();
		return Info.Instance.IsInGamepad() & flag & flag2;
	}

	protected override bool OnGetPanelSwitchOpen()
	{
		bool flag = RouletteModel.Instance.IsFunctionRouletteOpen();
		bool flag2 = FunctionModel.Instance.IsOpen(10026);
		return Info.Instance.IsInGamepad() & flag2 & flag;
	}

	protected override void OnRouletteTypeSwitch()
	{
		bool flag = RouletteType == ERouletteType.Explore;
		RouletteType = (flag ? ERouletteType.Function : ERouletteType.Explore);
		RouletteModel.Instance.SaveRouletteActionOpenConfig(ActionType, RouletteType);
	}

	public override Nullable GetToggle1State()
	{
		bool flag = RouletteType == ERouletteType.Explore;
		if (RouletteModel.Instance.IsExploreRouletteOpen())
		{
			return (EToggleState)(flag ? 1 : 0);
		}
		return (EToggleState)2;
	}

	public override Nullable GetToggle2State()
	{
		return (EToggleState)(RouletteType == ERouletteType.Function);
	}

	protected override bool OnGetCanOpenAssembly(ERouletteType rouletteType)
	{
		bool result = true;
		RouletteListDataBase value2;
		if (rouletteType == ERouletteType.Explore && RouletteModel.Instance.RouletteListDataMap.TryGetValue(ERouletteType.Explore, out RouletteListDataBase value) && value.IsRouletteReplace())
		{
			result = false;
		}
		else if (rouletteType == ERouletteType.Function && RouletteModel.Instance.RouletteListDataMap.TryGetValue(ERouletteType.Function, out value2) && value2.IsRouletteReplace())
		{
			result = false;
		}
		return result;
	}

	protected override List<(List<int>, ERouletteComponentNode, ERouletteGridType)> OnGetExploreRouletteDataMap()
	{
		if (RouletteModel.Instance.RouletteListDataMap.TryGetValue(ERouletteType.Explore, out RouletteListDataBase value))
		{
			return value.GetRouletteDataMap();
		}
		return new List<(List<int>, ERouletteComponentNode, ERouletteGridType)>();
	}

	protected override int OnGetRouletteGridId(int index, ERouletteGridType gridType)
	{
		if (RouletteModel.Instance.RouletteListDataMap.TryGetValue(RouletteType, out RouletteListDataBase value))
		{
			return value.GetRouletteGridId(index, gridType, useDisplay: true).GetValueOrDefault();
		}
		return 0;
	}

	protected override string OnGetActionName()
	{
		string actionName = RouletteModel.Instance.GetRouletteActionName[ActionType];
		return RouletteModel.Instance.GetRouletteMainAction(actionName);
	}

	protected override void OnDestroy()
	{
		if (RouletteComponentExplore != null)
		{
			RouletteComponentExplore.Destroy();
			RouletteComponentExplore = null;
		}
		if (RouletteComponentFunction != null)
		{
			RouletteComponentFunction.Destroy();
			RouletteComponentFunction = null;
		}
	}
}
