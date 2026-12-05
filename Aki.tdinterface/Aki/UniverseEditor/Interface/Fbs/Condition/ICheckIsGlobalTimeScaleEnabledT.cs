namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckIsGlobalTimeScaleEnabledT
{
	public ECondition Type { get; set; }

	public bool Enabled { get; set; }

	public ICheckIsGlobalTimeScaleEnabledT()
	{
		Type = ECondition.CompareVar;
		Enabled = false;
	}
}
