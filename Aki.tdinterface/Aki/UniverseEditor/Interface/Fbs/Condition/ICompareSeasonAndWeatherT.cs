namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareSeasonAndWeatherT
{
	public ECondition Type { get; set; }

	public ECompare Compare { get; set; }

	public int Season { get; set; }

	public int Weather { get; set; }

	public byte NullMask { get; set; }

	public ICompareSeasonAndWeatherT()
	{
		Type = ECondition.CompareVar;
		Compare = ECompare.Eq;
		Season = 0;
		Weather = 0;
		NullMask = 0;
	}
}
