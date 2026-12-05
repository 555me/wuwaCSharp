namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IFeatureCollectionLevelT
{
	public EFormationRoleInfoType Type { get; set; }

	public int Id { get; set; }

	public ECompare Compare { get; set; }

	public int Level { get; set; }

	public IFeatureCollectionLevelT()
	{
		Type = EFormationRoleInfoType.RoleLevel;
		Id = 0;
		Compare = ECompare.Eq;
		Level = 0;
	}
}
