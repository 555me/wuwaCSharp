using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRenderSpecifiedRangeComponentT
{
	public bool Disabled { get; set; }

	public IConditionGroupT Condition { get; set; }

	public TRenderSpecifiedRangeConfigUnion RenderConfig { get; set; }

	public byte NullMask { get; set; }

	public IRenderSpecifiedRangeComponentT()
	{
		Disabled = false;
		Condition = null;
		RenderConfig = null;
		NullMask = 0;
	}
}
