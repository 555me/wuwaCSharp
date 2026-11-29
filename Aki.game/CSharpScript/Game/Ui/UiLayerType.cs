using System;

namespace CSharpScript.Game.Ui;

public class UiLayerType
{
	public const int TIP_LAYER_UNIT_COUNT = 3;

	public const int LOADING_LAYER_UNIT_COUNT = 2;

	public const int BATTLE_VIEW_UNIT_COUNT = 3;

	public const int NORMAL_CONTAINER_TYPE = 4098;

	public const int PLOT_CONTAINER_TYPE = 4;

	public const int NORMAL_PLOT_CONTAINER_TYPE = 4102;

	public const int IGNORE_MASK_TYPE = 384;

	public const int UIBLUR_TYPE = 70;

	public const int BLOCKCLICK_TYPE = 70;

	public const int MULTIPLE_VIEW_TYPE = 128;

	public const int MOBILE_SWITCH_ALLOW_VIEW_TYPE = 6144;

	public const int LOADING_VIEW_NODE_TYPE = 0;

	public const int SE_COVER_LOADING_VIEW_NODE_TYPE = 1;

	[StaticVariableRuleIgnore]
	public static readonly ELayerType[] LayerTypeEnumValues = Enum.GetValues<ELayerType>();
}
