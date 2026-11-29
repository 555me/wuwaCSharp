namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckIsEntityTimeScaleEnabledT
{
	public ECondition Type { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public bool Enabled { get; set; }

	public ICheckIsEntityTimeScaleEnabledT()
	{
		Type = ECondition.CompareVar;
		Target = null;
		Enabled = false;
	}
}
