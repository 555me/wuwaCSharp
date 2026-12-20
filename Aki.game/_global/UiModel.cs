using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;

public class UiModel : Singleton
{
	public readonly Dictionary<EUiViewName, UiViewBase> HudMap = new Dictionary<EUiViewName, UiViewBase>();

	public readonly Stack<UiViewBase> NormalStack = new Stack<UiViewBase>();

	public readonly Stack<UiViewBase> PlotNormalStack = new Stack<UiViewBase>();

	public readonly List<UiViewBase> PopList = new List<UiViewBase>();

	public readonly Dictionary<string, FloatViewQueue> FloatQueueMap = new Dictionary<string, FloatViewQueue>();

	public readonly Dictionary<string, UiViewBase> ShowViewMap = new Dictionary<string, UiViewBase>();

	public readonly Dictionary<string, UiViewBase> HideViewMap = new Dictionary<string, UiViewBase>();

	public readonly List<UiViewBase> GuideList = new List<UiViewBase>();

	public readonly Dictionary<EUiViewName, UiViewBase> LoadingMap = new Dictionary<EUiViewName, UiViewBase>();

	public readonly Dictionary<EUiViewName, UiViewBase> DebugMap = new Dictionary<EUiViewName, UiViewBase>();

	public readonly List<UiViewBase> NetWorkList = new List<UiViewBase>();

	private readonly HashSet<UiPanelBase> NpcIconViewUnitList = new HashSet<UiPanelBase>();

	public readonly HashSet<EUiViewName> ResetToViewWhiteSet = new HashSet<EUiViewName> { EUiViewName.ReviveView };

	public bool IsInMainView;

	public bool InNormalQueue;

	public readonly HashSet<EUiViewName> SeamlessStackWhileList = new HashSet<EUiViewName> { EUiViewName.BattleView };

	public EUiViewName MainViewName = EUiViewName.BattleView;

	public readonly HashSet<EUiViewName> CanShowPlotViewWhiteList = new HashSet<EUiViewName>
	{
		EUiViewName.BattleView,
		EUiViewName.CommonGameMainView,
		EUiViewName.DangoAbyssWorldView,
		EUiViewName.PhantomArenaBattleDetailsView,
		EUiViewName.HonamiStoryTechnologyView,
		EUiViewName.LaHaiLuoCollectView,
		EUiViewName.RiLingCollectView,
		EUiViewName.MengZhouCollectView,
		EUiViewName.DrinksSelectRoleView,
		EUiViewName.DrinksGameplayView,
		EUiViewName.DrinksShowView,
		EUiViewName.GuessJokerSelectRoleView,
		EUiViewName.TetrisGameView,
		EUiViewName.VillageInfrWorldBuildView
	};

	public HashSet<EUiViewName> NormalStackBottomWhiteSet = new HashSet<EUiViewName>
	{
		EUiViewName.LoginView,
		EUiViewName.LoginDebugView,
		EUiViewName.CreateCharacterView,
		EUiViewName.MobileSwitchInputView
	};

	private static UiModel? _instance;

	public static UiModel Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiModel();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public UiViewBase? GetTopView(ELayerType layer)
	{
		switch (layer)
		{
		case ELayerType.Normal:
			return NormalStack.Peek();
		case ELayerType.Pop:
			if (PopList.Count <= 0)
			{
				return null;
			}
			return PopList[PopList.Count - 1];
		case ELayerType.HUD:
		{
			UiViewBase result2 = null;
			if (HudMap.Count > 0)
			{
				foreach (UiViewBase value in HudMap.Values)
				{
					result2 = value;
				}
			}
			return result2;
		}
		case ELayerType.Plot:
			return PlotNormalStack.Peek();
		case ELayerType.NetWork:
			if (NetWorkList.Count <= 0)
			{
				return null;
			}
			return NetWorkList[NetWorkList.Count - 1];
		case ELayerType.Loading:
		{
			UiViewBase result = null;
			if (LoadingMap.Count > 0)
			{
				foreach (UiViewBase value2 in LoadingMap.Values)
				{
					result = value2;
				}
			}
			return result;
		}
		case ELayerType.Guide:
			if (GuideList.Count <= 0)
			{
				return null;
			}
			return GuideList[GuideList.Count - 1];
		default:
			return null;
		}
	}

	public void AddNpcIconViewUnit(UiPanelBase npcIconView)
	{
		if (!NpcIconViewUnitList.Contains(npcIconView))
		{
			NpcIconViewUnitList.Add(npcIconView);
		}
	}

	public void RemoveNpcIconViewUnit(UiPanelBase npcIconView)
	{
		if (NpcIconViewUnitList.Contains(npcIconView))
		{
			NpcIconViewUnitList.Remove(npcIconView);
		}
	}

	public void SetNpcIconViewListShowState(bool visible)
	{
		foreach (UiPanelBase npcIconViewUnit in NpcIconViewUnitList)
		{
			if (npcIconViewUnit is NpcIconComponentView npcIconComponentView)
			{
				npcIconComponentView.SetGlobalVisibility(visible);
			}
			else
			{
				npcIconViewUnit.GetRootItem().SetUIActive(visible);
			}
		}
	}

	public UiViewBase? GetFloatView(EUiViewName name)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Nullable uiFloatConfig = UiViewConfig.Instance.GetUiFloatConfig(name);
		if (!uiFloatConfig.HasValue)
		{
			return null;
		}
		UiFloatConfig value = uiFloatConfig.Value;
		string text;
		if (!StringUtils.IsEmpty(value.Area))
		{
			value = uiFloatConfig.Value;
			text = value.Area;
		}
		else
		{
			text = name;
		}
		string key = text;
		return ShowViewMap.GetValueOrDefault(key);
	}

	public UiViewBase? PeekNormalView(int offsetFromTop = 0)
	{
		if (NormalStack.Size <= offsetFromTop)
		{
			return null;
		}
		int num = NormalStack.Size - 1 - offsetFromTop;
		int num2 = 0;
		foreach (UiViewBase item in NormalStack)
		{
			if (num2 == num)
			{
				return item;
			}
			num2++;
		}
		return null;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiModel? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
