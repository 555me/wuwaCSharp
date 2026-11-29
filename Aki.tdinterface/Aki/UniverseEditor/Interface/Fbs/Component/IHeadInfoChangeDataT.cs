using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHeadInfoChangeDataT
{
	public IConditionGroupT Conditions { get; set; }

	public string TidName { get; set; }

	public string Icon { get; set; }

	public string TidSecondaryName { get; set; }

	public IHeadInfoChangeDataT()
	{
		Conditions = null;
		TidName = null;
		Icon = null;
		TidSecondaryName = null;
	}
}
