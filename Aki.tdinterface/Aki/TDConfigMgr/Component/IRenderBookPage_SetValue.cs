using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IRenderBookPage_SetValue
{
	public ERenderSpecifiedRangeType Type;

	public int Radius;

	public ITargetEntityType CenterTarget;

	public string AkEvent;
}
