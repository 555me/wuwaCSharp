namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenLevelQteT
{
	public EOpenQteType Type { get; set; }

	public TTargetEntityUnion LevelQteEntity { get; set; }

	public IOpenLevelQteT()
	{
		Type = EOpenQteType.PanelQte;
		LevelQteEntity = null;
	}
}
