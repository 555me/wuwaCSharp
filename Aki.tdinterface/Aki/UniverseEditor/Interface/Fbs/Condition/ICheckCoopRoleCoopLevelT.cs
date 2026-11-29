namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckCoopRoleCoopLevelT
{
	public ECheckSystemStateType Type { get; set; }

	public int CoopRoleId { get; set; }

	public ECompare Compare { get; set; }

	public int Level { get; set; }

	public ICheckCoopRoleCoopLevelT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		CoopRoleId = 0;
		Compare = ECompare.Eq;
		Level = 0;
	}
}
