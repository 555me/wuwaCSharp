namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICdRefreshRuleT
{
	public ERefreshRule Type { get; set; }

	public int Cd { get; set; }

	public ICdRefreshRuleT()
	{
		Type = ERefreshRule.CD;
		Cd = 0;
	}
}
