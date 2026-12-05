using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFinishTetrisT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public int OriginPosEntityId { get; set; }

	public TTetrisPlayModeUnion PlayMode { get; set; }

	public ETetrisDirection Direction { get; set; }

	public float PrepareTime { get; set; }

	public float FallSpeed { get; set; }

	public ITetrisIndexedBoardT PresetBlocks { get; set; }

	public List<string> AvailableCombineBlocks { get; set; }

	public TVarRefUnion IsSuccessVar { get; set; }

	public TVarRefUnion IsInitializedVar { get; set; }

	public byte NullMask { get; set; }

	public IFinishTetrisT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		OriginPosEntityId = 0;
		PlayMode = null;
		Direction = ETetrisDirection.UpDown;
		PrepareTime = 0f;
		FallSpeed = 0f;
		PresetBlocks = null;
		AvailableCombineBlocks = null;
		IsSuccessVar = null;
		IsInitializedVar = null;
		NullMask = 0;
	}
}
