using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelAi;

public class LevelAiNode : IStaticVariableResetter
{
	private static int UidGenerator;

	private readonly int Uid = ++UidGenerator;

	private CreatureDataComponent? CreatureDataComp;

	private CharacterPlanComponent? CharacterPlanComp;

	protected string Description = "";

	public CreatureDataComponent CreatureDataComponent => CreatureDataComp;

	public CharacterPlanComponent CharacterPlanComponent => CharacterPlanComp;

	static LevelAiNode()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public virtual void Serialize(CharacterPlanComponent ownerComponent, CreatureDataComponent creatureDataComp, string description, ActionParams? @params = null)
	{
		CharacterPlanComp = ownerComponent;
		CreatureDataComp = creatureDataComp;
		Description = description;
	}

	public void PrintDescription(string reason, params ReadOnlySpan<(string, object?)> pairs)
	{
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UidGenerator = 0;
	}
}
