using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFinishRollBlockT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public int CenterEntityId { get; set; }

	public int InteractEntityId { get; set; }

	public List<ERollBlockInteractType> InteractTypes { get; set; }

	public List<TRollBlockLaunchMethodUnion> LaunchMethod { get; set; }

	public int RollBlockGroupId { get; set; }

	public int RollBlockTemplateId { get; set; }

	public TVarRefUnion CurrentDifficultyVarRef { get; set; }

	public TVarRefUnion AllDifficultyCountVarRef { get; set; }

	public List<IActionInfoT> EnterActions { get; set; }

	public List<IActionInfoT> ExitActions { get; set; }

	public List<IActionInfoT> CompleteActions { get; set; }

	public byte NullMask { get; set; }

	public IFinishRollBlockT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		CenterEntityId = 0;
		InteractEntityId = 0;
		InteractTypes = null;
		LaunchMethod = null;
		RollBlockGroupId = 0;
		RollBlockTemplateId = 0;
		CurrentDifficultyVarRef = null;
		AllDifficultyCountVarRef = null;
		EnterActions = null;
		ExitActions = null;
		CompleteActions = null;
		NullMask = 0;
	}
}
