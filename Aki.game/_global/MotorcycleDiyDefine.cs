using System;
using System.Collections.Generic;

public class MotorcycleDiyDefine : IStaticVariableResetter
{
	public const string MOTORCYCLE_DIY_TAB_VIEW_CAMERA_CONFIG_ID = "摩托车自定义界面";

	public const string MOTORCYCLE_DIY_ROOT_VIEW_CAMERA_CONFIG_ID = "摩托车贴纸界面";

	public const string MOTORCYCLE_DIY_IMPORT_VIEW_CAMERA_CONFIG_ID = "摩托车预设界面";

	public const string MOTORCYCLE_DIY_SKIN_VIEW_MODEL_ROTATE_CONFIG_ID = "摩托车皮肤旋转";

	public const string MOTORCYCLE_DIY_NONE_ICON_PATH = "/Game/Aki/UI/UIResources/Common/Image/Com/T_ComItemNoneIcon.T_ComItemNoneIcon";

	public static int[] MOTORCYCLE_DIY_STICKER_PART;

	public static int[] MOTORCYCLE_DIY_DECORATION_PART;

	public static Dictionary<EOutlookType, string> OutlookToSkinCustomizeIconMap;

	public static Dictionary<EOutlookType, string> OutlookToSkinCustomizeNameMap;

	static MotorcycleDiyDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		MOTORCYCLE_DIY_STICKER_PART = new int[3] { 1, 2, 3 };
		MOTORCYCLE_DIY_DECORATION_PART = new int[2] { 1, 2 };
		OutlookToSkinCustomizeIconMap = new Dictionary<EOutlookType, string>
		{
			{
				EOutlookType.Frame,
				"SP_MotorSkinFrameCustomlizeIcon"
			},
			{
				EOutlookType.Sticker,
				"SP_MotorSkinStickerCustomlizeIcon"
			},
			{
				EOutlookType.Decoration,
				"SP_MotorSkinDecorationCustomlizeIcon"
			}
		};
		OutlookToSkinCustomizeNameMap = new Dictionary<EOutlookType, string>
		{
			{
				EOutlookType.Frame,
				"MotorFrame"
			},
			{
				EOutlookType.Sticker,
				"MotorSticker"
			},
			{
				EOutlookType.Decoration,
				"MotorDecorations"
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		MOTORCYCLE_DIY_STICKER_PART = null;
		MOTORCYCLE_DIY_DECORATION_PART = null;
		OutlookToSkinCustomizeIconMap = null;
		OutlookToSkinCustomizeNameMap = null;
	}
}
