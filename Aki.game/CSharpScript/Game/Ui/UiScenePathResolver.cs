using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

public class UiScenePathResolver : IStaticVariableResetter
{
	private static Dictionary<EUiViewName, EUiViewName>? _uiViewToRootViewForUiScene;

	public static Dictionary<EUiViewName, EUiViewName> UiViewToRootViewForUiScene => _uiViewToRootViewForUiScene;

	static UiScenePathResolver()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_uiViewToRootViewForUiScene = new Dictionary<EUiViewName, EUiViewName>
		{
			{
				EUiViewName.RoleBreachView,
				EUiViewName.RoleRootView
			},
			{
				EUiViewName.RoleSkillView,
				EUiViewName.RoleRootView
			},
			{
				EUiViewName.RoleBreachSuccessView,
				EUiViewName.RoleRootView
			},
			{
				EUiViewName.RoleElementView,
				EUiViewName.RoleRootView
			},
			{
				EUiViewName.RoleAttributeDetailView,
				EUiViewName.RoleRootView
			},
			{
				EUiViewName.RoleLevelUpView,
				EUiViewName.RoleRootView
			},
			{
				EUiViewName.RoleFavorInfoView,
				EUiViewName.RoleRootView
			},
			{
				EUiViewName.RoleSelectionView,
				EUiViewName.RoleRootView
			},
			{
				EUiViewName.PhantomBattleFettersView,
				EUiViewName.RoleRootView
			},
			{
				EUiViewName.RoleDevRootView,
				EUiViewName.RoleRootView
			},
			{
				EUiViewName.RoleSkillMergeView,
				EUiViewName.RoleRootView
			},
			{
				EUiViewName.RoleDevelopRootView,
				EUiViewName.RoleRootView
			},
			{
				EUiViewName.WeaponReplaceView,
				EUiViewName.WeaponRootView
			},
			{
				EUiViewName.WeaponBreachSuccessView,
				EUiViewName.WeaponRootView
			},
			{
				EUiViewName.WeaponResonanceSuccessView,
				EUiViewName.WeaponRootView
			},
			{
				EUiViewName.SkinRootView,
				EUiViewName.WeaponRootView
			},
			{
				EUiViewName.VisionRecoveryResultView,
				EUiViewName.CalabashRootView
			},
			{
				EUiViewName.VisionRecoveryBatchResultView,
				EUiViewName.CalabashRootView
			},
			{
				EUiViewName.VisionRefineResultView,
				EUiViewName.CalabashRootView
			},
			{
				EUiViewName.VisionRefineSubResultView,
				EUiViewName.CalabashRootView
			},
			{
				EUiViewName.GachaScanView,
				EUiViewName.DrawMainView
			},
			{
				EUiViewName.WeeklyRogueAttributeDetailView,
				EUiViewName.WeeklyRogueInfo
			},
			{
				EUiViewName.PhantomManageConfigView,
				EUiViewName.CalabashRootView
			},
			{
				EUiViewName.SurvivorsAttributeDetailView,
				EUiViewName.SurvivorsHandbookView
			},
			{
				EUiViewName.MotorcycleTechTreeDetailView,
				EUiViewName.MotorcycleRootView
			},
			{
				EUiViewName.MotorcycleTechTreeLevelDetailView,
				EUiViewName.MotorcycleRootView
			},
			{
				EUiViewName.MotorcycleLevelAttrDetailView,
				EUiViewName.MotorcycleRootView
			},
			{
				EUiViewName.MotorcycleConditionView,
				EUiViewName.MotorcycleRootView
			},
			{
				EUiViewName.MotorcycleLevelUpView,
				EUiViewName.MotorcycleRootView
			},
			{
				EUiViewName.MotorcycleDiyRootView,
				EUiViewName.MotorcycleRootView
			},
			{
				EUiViewName.MotorcycleDiyEditRootView,
				EUiViewName.MotorcycleRootView
			},
			{
				EUiViewName.MotorcycleDiyEditOverviewView,
				EUiViewName.MotorcycleRootView
			},
			{
				EUiViewName.MotorcycleDiyImportPresetView,
				EUiViewName.MotorcycleRootView
			},
			{
				EUiViewName.MotorcycleDiyOverviewView,
				EUiViewName.MotorcycleRootView
			},
			{
				EUiViewName.MotorcycleDiySkinView,
				EUiViewName.MotorcycleRootView
			},
			{
				EUiViewName.MotorcycleScenePopupView,
				EUiViewName.MotorcycleRootView
			},
			{
				EUiViewName.TeamSceneRoleSelectView,
				EUiViewName.Formation3DView
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_uiViewToRootViewForUiScene = null;
	}
}
