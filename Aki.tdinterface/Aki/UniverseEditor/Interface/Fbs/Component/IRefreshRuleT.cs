namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRefreshRuleT
{
	public ERefreshRule Type { get; set; }

	public IRefreshRuleT()
	{
		Type = ERefreshRule.CD;
	}
}
