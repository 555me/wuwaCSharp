namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideRangeTypeT
{
	public EHideType Type { get; set; }

	public IHideRangeTypeT()
	{
		Type = EHideType.WorldMonsterAndMonsterTreasure;
	}
}
