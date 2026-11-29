namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IGmRoguelikeStartInGmT
{
	public EGmCommand Type { get; set; }

	public int DungeonId { get; set; }

	public int SeasonId { get; set; }

	public int Inherit { get; set; }

	public int RoleId { get; set; }

	public IGmRoguelikeStartInGmT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		DungeonId = 0;
		SeasonId = 0;
		Inherit = 0;
		RoleId = 0;
	}
}
