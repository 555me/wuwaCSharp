using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFixedDateTimeRefreshRuleT
{
	public ERefreshRule Type { get; set; }

	public int Hours { get; set; }

	public int Minutes { get; set; }

	public int Seconds { get; set; }

	public int RefreshRate { get; set; }

	public IConditionGroupT Condition { get; set; }

	public byte NullMask { get; set; }

	public IFixedDateTimeRefreshRuleT()
	{
		Type = ERefreshRule.CD;
		Hours = 0;
		Minutes = 0;
		Seconds = 0;
		RefreshRate = 0;
		Condition = null;
		NullMask = 0;
	}
}
