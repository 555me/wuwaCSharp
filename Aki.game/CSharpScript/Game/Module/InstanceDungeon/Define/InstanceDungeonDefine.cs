using System;
using CSharpScript.Game.Module.AdventureGuide;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonDefine : IStaticVariableResetter
{
	public const int DUNGEON_ARCHIVE_HELP_ID = 242;

	public static EDungeonSubType[]? TrialRoleSkipCheckInstanceType;

	static InstanceDungeonDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		TrialRoleSkipCheckInstanceType = new EDungeonSubType[4]
		{
			EDungeonSubType.RhythmShip,
			EDungeonSubType.PinballBattle,
			EDungeonSubType.DangoBrawl,
			EDungeonSubType.MechaSync
		};
	}

	public static void ResetStaticDefaultValue()
	{
		TrialRoleSkipCheckInstanceType = null;
	}
}
