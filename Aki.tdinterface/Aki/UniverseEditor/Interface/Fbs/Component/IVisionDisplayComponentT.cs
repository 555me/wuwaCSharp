using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVisionDisplayComponentT
{
	public bool Disabled { get; set; }

	public bool IsNeedInView { get; set; }

	public bool IsBanOcclusion { get; set; }

	public int ViewEntityId { get; set; }

	public bool IsBornInTargetPoint { get; set; }

	public IConditionGroupT Condition { get; set; }

	public byte NullMask { get; set; }

	public IVisionDisplayComponentT()
	{
		Disabled = false;
		IsNeedInView = false;
		IsBanOcclusion = false;
		ViewEntityId = 0;
		IsBornInTargetPoint = false;
		Condition = null;
		NullMask = 0;
	}
}
