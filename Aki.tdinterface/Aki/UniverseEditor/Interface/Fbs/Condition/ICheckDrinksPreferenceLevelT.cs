namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDrinksPreferenceLevelT
{
	public ECondition Type { get; set; }

	public ECompare Compare { get; set; }

	public EDrinksPreferenceLevel Level { get; set; }

	public ICheckDrinksPreferenceLevelT()
	{
		Type = ECondition.CompareVar;
		Compare = ECompare.Eq;
		Level = EDrinksPreferenceLevel.DisLike;
	}
}
