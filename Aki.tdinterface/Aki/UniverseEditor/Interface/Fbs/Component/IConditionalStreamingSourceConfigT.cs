using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConditionalStreamingSourceConfigT
{
	public IConditionGroupT Condition { get; set; }

	public IStreamingSourceConfigT StreamingSourceConfig { get; set; }

	public IConditionalStreamingSourceConfigT()
	{
		Condition = null;
		StreamingSourceConfig = null;
	}
}
