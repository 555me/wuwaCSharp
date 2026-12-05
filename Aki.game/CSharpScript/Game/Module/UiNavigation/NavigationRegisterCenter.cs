using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.UiNavigation.New.PhantomArena;
using CSharpScript.Game.Module.UiNavigation.New.Vision;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationRegisterCenter : IStaticVariableResetter
{
	private static Dictionary<ENavigationSelectableDefine, Type>? _selectableCtorMap;

	private static Dictionary<ESpecialPanelHandleDefine, Type>? _panelHandleCtorMap;

	private static Dictionary<ENavigationSelectableDefine, Type> SelectableCtorMap => _selectableCtorMap;

	private static Dictionary<ESpecialPanelHandleDefine, Type> PanelHandleCtorMap => _panelHandleCtorMap;

	static NavigationRegisterCenter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void Init()
	{
		RegisterNavigationComponent();
		RegisterNavigationSpecialPanelHandle();
	}

	private static void RegisterNavigationComponent()
	{
		foreach (KeyValuePair<ENavigationSelectableDefine, Type> item in SelectableCtorMap)
		{
			NavigationSelectableCreator.RegisterNavigationBehavior(item.Key.ToString(), item.Value);
		}
	}

	private static void RegisterNavigationSpecialPanelHandle()
	{
		foreach (KeyValuePair<ESpecialPanelHandleDefine, Type> item in PanelHandleCtorMap)
		{
			NavigationPanelHandleCreator.RegisterSpecialPanelHandle(item.Key.ToString(), item.Value);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		_selectableCtorMap = new Dictionary<ENavigationSelectableDefine, Type>
		{
			{
				ENavigationSelectableDefine.Button,
				typeof(NavigationButton)
			},
			{
				ENavigationSelectableDefine.Toggle,
				typeof(NavigationToggle)
			},
			{
				ENavigationSelectableDefine.Scrollbar,
				typeof(NavigationScrollbar)
			},
			{
				ENavigationSelectableDefine.Slider,
				typeof(NavigationSlider)
			},
			{
				ENavigationSelectableDefine.DragComponent,
				typeof(NavigationDragComponent)
			},
			{
				ENavigationSelectableDefine.Selectable,
				typeof(NavigationSelectable)
			},
			{
				ENavigationSelectableDefine.VisionReplaceViewToggle,
				typeof(NavigationVisionToggle)
			},
			{
				ENavigationSelectableDefine.VisionTabViewToggle,
				typeof(NavigationVisionTabViewToggle)
			},
			{
				ENavigationSelectableDefine.VisionTabViewReplaceButton,
				typeof(NavigationVisionTabViewReplaceButton)
			},
			{
				ENavigationSelectableDefine.FunctionPageButton,
				typeof(NavigationFunctionPageButton)
			},
			{
				ENavigationSelectableDefine.FunctionPageLeftButton,
				typeof(NavigationFunctionPageLeftButton)
			},
			{
				ENavigationSelectableDefine.FunctionPageRightButton,
				typeof(NavigationFunctionPageRightButton)
			},
			{
				ENavigationSelectableDefine.RoleSkillTreeToggle,
				typeof(NavigationRoleSkillTreeToggle)
			},
			{
				ENavigationSelectableDefine.RoleSkillTreeExitButton,
				typeof(NavigationRoleSkillTreeExitButton)
			},
			{
				ENavigationSelectableDefine.RoleSkillPreviewToggle,
				typeof(NavigationRoleSkillPreviewToggle)
			},
			{
				ENavigationSelectableDefine.RoleSkillPreviewExitButton,
				typeof(NavigationRoleSkillPreviewExitButton)
			},
			{
				ENavigationSelectableDefine.RoleResonanceToggle,
				typeof(NavigationRoleResonanceToggle)
			},
			{
				ENavigationSelectableDefine.RoleResonanceLockToggle,
				typeof(NavigationRoleResonanceLockToggle)
			},
			{
				ENavigationSelectableDefine.RoleResonanceExitButton,
				typeof(NavigationRoleResonanceExitButton)
			},
			{
				ENavigationSelectableDefine.InventoryDestroyEnterButton,
				typeof(NavigationInventoryDestroyEnterButton)
			},
			{
				ENavigationSelectableDefine.InventoryDestroyExitButton,
				typeof(NavigationInventoryDestroyExitButton)
			},
			{
				ENavigationSelectableDefine.InventoryItemGridToggle,
				typeof(NavigationInventoryItemGridToggle)
			},
			{
				ENavigationSelectableDefine.RouletteExitButton,
				typeof(NavigationRouletteExitButton)
			},
			{
				ENavigationSelectableDefine.RoguelikeGridToggle,
				typeof(NavigationRoguelikeGridToggle)
			},
			{
				ENavigationSelectableDefine.QuestTitleToggle,
				typeof(NavigationQuestTitleToggle)
			},
			{
				ENavigationSelectableDefine.VisionReplaceSortTabToggle,
				typeof(NavigationVisionReplaceSortTabToggle)
			},
			{
				ENavigationSelectableDefine.CalabashDetailExitBtn,
				typeof(NavigationCalabashDetailExitButton)
			},
			{
				ENavigationSelectableDefine.VisionAssembleToggle,
				typeof(NavigationVisionAssembleToggle)
			},
			{
				ENavigationSelectableDefine.VisionAssembleCompareToggle,
				typeof(NavigationVisionAssembleCompareToggle)
			},
			{
				ENavigationSelectableDefine.CommonRefreshNavigationButton,
				typeof(NavigationCommonRefreshNavigationButton)
			},
			{
				ENavigationSelectableDefine.PhantomArenaOwnHandToggle,
				typeof(NavigationPhantomArenaOwnHandToggle)
			},
			{
				ENavigationSelectableDefine.PhantomArenaOwnBattleToggle,
				typeof(NavigationPhantomArenaOwnBattleToggle)
			},
			{
				ENavigationSelectableDefine.PhantomArenaOwnFunctionalToggle,
				typeof(NavigationPhantomArenaOwnFunctionalToggle)
			},
			{
				ENavigationSelectableDefine.PhantomArenaOpponentBattleToggle,
				typeof(NavigationPhantomArenaOpponentBattleToggle)
			},
			{
				ENavigationSelectableDefine.PhantomArenaOpponentFunctionalToggle,
				typeof(NavigationPhantomArenaOpponentFunctionalToggle)
			},
			{
				ENavigationSelectableDefine.PhantomArenaVisionButton,
				typeof(NavigationPhantomArenaVisionButton)
			},
			{
				ENavigationSelectableDefine.PhantomArenaEmptyButton,
				typeof(NavigationPhantomArenaEmptyButton)
			},
			{
				ENavigationSelectableDefine.PhantomArenaCardToggle,
				typeof(NavigationPhantomArenaCardToggle)
			},
			{
				ENavigationSelectableDefine.PhantomManageConfigGridBig,
				typeof(NavigationPhantomManageConfigGridBig)
			},
			{
				ENavigationSelectableDefine.HonamiStoryGridItem,
				typeof(NavigationHonamiStoryGridItem)
			},
			{
				ENavigationSelectableDefine.CantFocusInScrollOrLayoutByJumpGroup,
				typeof(NavigationCantFocusInScrollOrLayoutByJumpGroupButton)
			},
			{
				ENavigationSelectableDefine.FormationSelectPosition,
				typeof(FormationSelectPositionButton)
			},
			{
				ENavigationSelectableDefine.ReFindMultipleScrollGridToggle,
				typeof(NavigationReFindMultipleScrollGridToggle)
			},
			{
				ENavigationSelectableDefine.NavigationChatTalkToggle,
				typeof(NavigationChatTalkToggle)
			},
			{
				ENavigationSelectableDefine.NavigationChatPhraseToggle,
				typeof(NavigationChatPhraseToggle)
			},
			{
				ENavigationSelectableDefine.NavigationChatTalkPartnerToggle,
				typeof(NavigationChatTalkPartnerToggle)
			}
		};
		_panelHandleCtorMap = new Dictionary<ESpecialPanelHandleDefine, Type>
		{
			{
				ESpecialPanelHandleDefine.Default,
				typeof(BasePanelHandle)
			},
			{
				ESpecialPanelHandleDefine.VisionChooseMain,
				typeof(VisionChooseMainPanelHandle)
			},
			{
				ESpecialPanelHandleDefine.FunctionView,
				typeof(FunctionViewPanelHandle)
			},
			{
				ESpecialPanelHandleDefine.RoleSkill,
				typeof(RoleSkillPanelHandle)
			},
			{
				ESpecialPanelHandleDefine.RoleResonance,
				typeof(RoleResonancePanelHandle)
			},
			{
				ESpecialPanelHandleDefine.Inventory,
				typeof(InventoryViewPanelHandle)
			},
			{
				ESpecialPanelHandleDefine.Roulette,
				typeof(RouletteViewPanelHandle)
			},
			{
				ESpecialPanelHandleDefine.ExploreReward,
				typeof(ExploreRewardPanelHandle)
			},
			{
				ESpecialPanelHandleDefine.VisionAssemble,
				typeof(VisionAssemblePanelHandle)
			},
			{
				ESpecialPanelHandleDefine.PhantomArenaBattle,
				typeof(PhantomArenaBattlePanelHandle)
			},
			{
				ESpecialPanelHandleDefine.PhantomManageConfig,
				typeof(PhantomManageConfigPanelHandle)
			},
			{
				ESpecialPanelHandleDefine.HonamiStoryBackpack,
				typeof(HonamiStoryPanelHandle)
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_selectableCtorMap = null;
		_panelHandleCtorMap = null;
	}
}
