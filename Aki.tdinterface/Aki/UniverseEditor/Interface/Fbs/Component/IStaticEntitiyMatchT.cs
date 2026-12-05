namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStaticEntitiyMatchT
{
	public IEntityCategoryT Category { get; set; }

	public EEntityCategory CategoryType { get; set; }

	public byte NullMask { get; set; }

	public IStaticEntitiyMatchT()
	{
		Category = null;
		CategoryType = EEntityCategory.MonsterMatchType;
		NullMask = 0;
	}
}
