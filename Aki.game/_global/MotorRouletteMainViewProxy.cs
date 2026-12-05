using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using UnrealEngine;

public class MotorRouletteMainViewProxy : RouletteMainViewProxyBase
{
	private RouletteComponentMainExplore? RouletteComponentExplore;

	private RouletteComponentMainFunction? RouletteComponentFunction;

	private readonly List<ERouletteType> RouletteTypeList = new List<ERouletteType>
	{
		ERouletteType.Motor,
		ERouletteType.Function
	};

	protected override RouletteComponentMain OnGetRouletteComponent()
	{
		if (RouletteType == ERouletteType.Motor)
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
			foreach (ERouletteType rouletteType in RouletteTypeList)
			{
				if (RouletteModel.Instance.RouletteListDataMap.TryGetValue(rouletteType, out RouletteListDataBase value) && value.IsMainRouletteCanOpenView(checkTips: true))
				{
					return true;
				}
			}
			return false;
		}
		ERouletteType eRouletteType = RouletteModel.Instance.GetRouletteActionOpenConfig(ActionType);
		if (eRouletteType == ERouletteType.Explore)
		{
			eRouletteType = ERouletteType.Motor;
		}
		if (RouletteModel.Instance.RouletteListDataMap.TryGetValue(eRouletteType, out RouletteListDataBase value2))
		{
			return value2.IsMainRouletteCanOpenView(checkTips: true);
		}
		return false;
	}

	protected override ERouletteType OnGetRouletteType()
	{
		ERouletteType eRouletteType = RouletteModel.Instance.GetRouletteActionOpenConfig(ActionType);
		if (eRouletteType == ERouletteType.Explore)
		{
			eRouletteType = ERouletteType.Motor;
		}
		bool flag = false;
		if (RouletteModel.Instance.RouletteListDataMap.TryGetValue(ERouletteType.Motor, out RouletteListDataBase value))
		{
			flag = value.IsMainRouletteCanOpenView(checkTips: false);
		}
		bool flag2 = RouletteModel.Instance.IsFunctionRouletteOpen();
		if (eRouletteType == ERouletteType.Function && !flag2)
		{
			return ERouletteType.Motor;
		}
		if (eRouletteType == ERouletteType.Motor && !flag)
		{
			return ERouletteType.Function;
		}
		return eRouletteType;
	}

	protected override bool OnGetCanSwitchType()
	{
		if (!Info.Instance.IsInGamepad())
		{
			return false;
		}
		foreach (ERouletteType rouletteType in RouletteTypeList)
		{
			if (RouletteModel.Instance.RouletteListDataMap.TryGetValue(rouletteType, out RouletteListDataBase value))
			{
				if (!value.IsMainRouletteCanOpenView(checkTips: false))
				{
					return false;
				}
				continue;
			}
			return false;
		}
		return true;
	}

	protected override bool OnGetPanelSwitchOpen()
	{
		if (!Info.Instance.IsInGamepad())
		{
			return false;
		}
		foreach (ERouletteType rouletteType in RouletteTypeList)
		{
			if (RouletteModel.Instance.RouletteListDataMap.TryGetValue(rouletteType, out RouletteListDataBase value))
			{
				if (!value.IsRouletteOpen())
				{
					return false;
				}
				continue;
			}
			return false;
		}
		return true;
	}

	protected override void OnRouletteTypeSwitch()
	{
		bool flag = RouletteType == ERouletteType.Motor;
		RouletteType = (flag ? ERouletteType.Function : ERouletteType.Motor);
		ERouletteType type = (flag ? ERouletteType.Function : ERouletteType.Explore);
		RouletteModel.Instance.SaveRouletteActionOpenConfig(ActionType, type);
	}

	public override Nullable GetToggle1State()
	{
		bool flag = RouletteType == ERouletteType.Motor;
		bool flag2 = false;
		if (RouletteModel.Instance.RouletteListDataMap.TryGetValue(ERouletteType.Motor, out RouletteListDataBase value))
		{
			flag2 = value.IsMainRouletteCanOpenView(checkTips: false);
		}
		if (flag2)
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
		if (rouletteType == ERouletteType.Function && RouletteModel.Instance.RouletteListDataMap.TryGetValue(ERouletteType.Function, out RouletteListDataBase value) && value.IsRouletteReplace())
		{
			return false;
		}
		return true;
	}

	protected override List<(List<int>, ERouletteComponentNode, ERouletteGridType)> OnGetExploreRouletteDataMap()
	{
		if (RouletteModel.Instance.RouletteListDataMap.TryGetValue(ERouletteType.Motor, out RouletteListDataBase value))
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
