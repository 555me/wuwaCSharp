using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Quest;

public class IAddInteractOption_SetValue
{
	public IInteractOption Option;

	public int EntityId;

	public bool? IsManualFinish;

	public bool? IsManualDelete;

	public string? InteractToken;
}
