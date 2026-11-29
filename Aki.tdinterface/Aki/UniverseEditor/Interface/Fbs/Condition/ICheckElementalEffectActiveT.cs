namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckElementalEffectActiveT
{
	public ECondition Type { get; set; }

	public bool IsActive { get; set; }

	public ICheckElementalEffectActiveT()
	{
		Type = ECondition.CompareVar;
		IsActive = false;
	}
}
