using System;
using System.Collections.Generic;

public class CalabashDefine : IStaticVariableResetter
{
	public const int VISION_RECOVERY_SLOT_MAX_NUM = 5;

	public const int VISION_RECOVERY_SORT_GROUP_ID = 31;

	public const int VISION_RECOVERT_FILTER_UNDEPERCATE = 0;

	public const int VISION_RECOVERT_FILTER_DEPERCATE = 1;

	public const int VISION_RECOVERT_FILTER_LOCK = 2;

	public const int VISION_REFINE_FILTER_QUALITY = 5;

	public const int VISION_REFINE_MAIN_SLOT_MAX_NUM = 10;

	public const int CALABASH_SPECIALUI_LEVEL = 26;

	public const int VISION_GOLD_QUALITY = 5;

	public const string VISION_REFINE_TAB_COST1_TEXT_ID = "Cost1";

	public const string VISION_REFINE_TAB_COST3_TEXT_ID = "Cost3";

	public const string VISION_REFINE_TAB_COST4_TEXT_ID = "Cost4";

	public const string VISION_REFINE_TAB_MAIN_TEXT_ID = "PrefabTextItem_PhantomMainAttribute_Text";

	public const string VISION_REFINE_TAB_SUB_TEXT_ID = "PrefabTextItem_PhantomSubAttribute_Text";

	public const string VISION_REFINE_SELECTED_TEXT_ID = "Text_ItemRecycleChosenTotal_text";

	public const string VISION_REFINE_UNSELECTED_TEXT_ID = "ErrorCode_200347_Text";

	public const string VISION_REFINE_DIRECT_VALUE_TEXT_ID = "RogueInfoViewShopPrice";

	public const string VISION_REFINE_PERCENTAGE_TEXT_ID = "Text_ExplorationDegree_Text";

	public const string VISION_REFINE_NON_UPGRADE_TEXT_ID = "Text_VisionRefineSubAttriLocked_Text";

	public const string VISION_REFINE_CAN_REFINE_WITH_NUMBER_TEXT_ID = "Text_VisionRefine_CanRefineWithNumber_Text";

	public const string VISION_REFINE_MAIN_INVALID_REASON_TEXT_ID = "Text_VisionRefineMain_InvalidReason_Text";

	public const string VISION_REFINE_SUB_INVALID_REASON_TEXT_ID = "Text_VisionRefineSub_InvalidReason_Text";

	public const string VISION_REFINE_ATTRIBUTE_PANEL_TITLE_TEXT_ID = "Text_VisionRefineAttributePanelTitle_Text";

	public const string VISION_REFINE_NO_NEED_CONFIRM_BOX_TEXT_ID = "Text_PlotSkipConfirmToggle_Text";

	public const string VISION_REFINE_SUB_ONLY_FULL_LEVEL_TIP_TEXT_ID = "Text_VisionRefineSub_InvalidTips_Text";

	public const string VISION_REFINE_ONLY_FIVE_STAR_TIP_TEXT_ID = "VisionRefineChooseCheck";

	public const string VISION_REFINE_CHOOSE_LIST_IS_FULL_TIP_TEXT_ID = "Text_VisionRefineChooseListFull_Text";

	public const string VISION_REFINE_SUB_LOCK_ALL_TIP_TEXT_ID = "Text_VisionRefineSubLockAll_Text";

	public const string VISION_REFINE_CHOSEN_LACK_TIP_TEXT_ID = "PrefabTextItem_PhantomRefineLackTip_Text";

	public const string VISION_REFINE_MATERIAL_LACK_TIP_TEXT_ID = "PrefabTextItem_PhantomRefineMaterialLackTip_Text";

	public const string VISION_REFINE_FUNCTION_NOT_OPEN_TIP_TEXT_ID = "Text_UnlockNotice_Text";

	public const string VISION_REFINE_MAIN_NOT_CHOOSE_ATTRIBUTE_TIP_TEXT_ID = "PrefabTextItem_PhantomRefineAttributeLackTip_Text";

	public const string VISION_REFINE_MAIN_NON_VALID_TIP_TEXT_ID = "Text_VisionRefineMain_BlockedTips_Text";

	public const string HAVE_AVAILABLE_ATTR_TEXT_ID = "Text_Refresh_HaveAvailableAttr";

	public static Dictionary<EVisionRecoveryTabViewType, string>? visionRecoveryTabViewTypeName;

	public static Dictionary<EVisionRefineCostType, string>? visionRefineCostMap;

	public static Dictionary<EVisionRefineRefineType, string>? visionRefineRefineMap;

	static CalabashDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		visionRecoveryTabViewTypeName = new Dictionary<EVisionRecoveryTabViewType, string>
		{
			{
				EVisionRecoveryTabViewType.NormalFusion,
				"PhantomRecycle_RandomModel"
			},
			{
				EVisionRecoveryTabViewType.DirectionalFusion,
				"PhantomRecycle_AimModel"
			}
		};
		visionRefineCostMap = new Dictionary<EVisionRefineCostType, string>
		{
			{
				EVisionRefineCostType.Cost4,
				"Cost4"
			},
			{
				EVisionRefineCostType.Cost3,
				"Cost3"
			},
			{
				EVisionRefineCostType.Cost1,
				"Cost1"
			}
		};
		visionRefineRefineMap = new Dictionary<EVisionRefineRefineType, string>
		{
			{
				EVisionRefineRefineType.Main,
				"PrefabTextItem_PhantomMainAttribute_Text"
			},
			{
				EVisionRefineRefineType.Sub,
				"PrefabTextItem_PhantomSubAttribute_Text"
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		visionRecoveryTabViewTypeName = null;
		visionRefineCostMap = null;
		visionRefineRefineMap = null;
	}
}
