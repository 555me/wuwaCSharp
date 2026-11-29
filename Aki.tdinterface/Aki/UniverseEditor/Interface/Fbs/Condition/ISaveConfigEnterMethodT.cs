namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ISaveConfigEnterMethodT
{
	public ECondition Type { get; set; }

	public ECompare Compare { get; set; }

	public ESaveConfigEnterMethod EnterMethod { get; set; }

	public ISaveConfigEnterMethodT()
	{
		Type = ECondition.CompareVar;
		Compare = ECompare.Eq;
		EnterMethod = ESaveConfigEnterMethod.FirstTime;
	}
}
