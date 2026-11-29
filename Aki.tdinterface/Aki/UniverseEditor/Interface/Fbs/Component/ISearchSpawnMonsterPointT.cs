namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISearchSpawnMonsterPointT
{
	public ERangeConstraint Type { get; set; }

	public int Radius { get; set; }

	public int TagId { get; set; }

	public byte NullMask { get; set; }

	public ISearchSpawnMonsterPointT()
	{
		Type = ERangeConstraint.SearchSpawnMonsterPoint;
		Radius = 0;
		TagId = 0;
		NullMask = 0;
	}
}
