using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Common.Define;

public static class SceneItemGraphDefine
{
	public const string SCENE_ITEM_GRAPH_DEBUG_KEY = "SceneItemGraphComponent";

	public const string SCENE_ITEM_GRAPH_EFFECT_DEBUG_KEY = "SceneItemGraphEffectComponent";

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EGraph3dEffectType, string> graph3dEffectPathMap = new Dictionary<EGraph3dEffectType, string> { 
	{
		(EGraph3dEffectType)0,
		"/Game/Aki/Effect/EffectGroup/BigWorld/3_7MSTL/DA_Fx_Group_Sl2_MSTL_WenHuoChi_Line.DA_Fx_Group_Sl2_MSTL_WenHuoChi_Line"
	} };

	public const float DEBUG_DRAW_PERSISTENT_DURATION = 100000000f;

	public const float DEBUG_DRAW_NODE_RADIUS = 25f;

	public const int DEBUG_DRAW_NODE_SEGMENTS = 12;

	public const float DEBUG_DRAW_LINE_THICKNESS = 3f;

	public const float DEBUG_DRAW_TEXT_Z_OFFSET = 40f;

	[StaticVariableRuleIgnore]
	public static readonly FLinearColor nodeColor = new FLinearColor(0f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	public static readonly FLinearColor edgeColor = new FLinearColor(0f, 1f, 1f, 1f);

	[StaticVariableRuleIgnore]
	public static readonly FLinearColor textColor = new FLinearColor(1f, 1f, 1f, 1f);

	public const float DEBUG_DRAW_SELECT_DURATION = 5f;

	public const float DEBUG_DRAW_SELECT_NODE_RADIUS = 35f;

	public const float DEBUG_DRAW_SELECT_ARROW_SIZE = 100f;

	public const float DEBUG_DRAW_SELECT_AWAY_DIR_LENGTH = 200f;

	public const float DEBUG_DRAW_SELECT_TEXT_Z_OFFSET = 70f;

	[StaticVariableRuleIgnore]
	public static readonly FLinearColor selectValidColor = new FLinearColor(0f, 0.3f, 1f, 1f);

	[StaticVariableRuleIgnore]
	public static readonly FLinearColor selectInvalidColor = new FLinearColor(1f, 0f, 0f, 1f);

	[StaticVariableRuleIgnore]
	public static readonly FLinearColor selectPickedColor = new FLinearColor(1f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	public static readonly FLinearColor selectAwayDirColor = new FLinearColor(1f, 0f, 1f, 1f);

	static SceneItemGraphDefine()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
	}
}
