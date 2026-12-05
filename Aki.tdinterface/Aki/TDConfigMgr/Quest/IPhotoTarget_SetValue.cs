using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Quest;

public class IPhotoTarget_SetValue
{
	public int EntityId;

	public string TidDescription;

	public bool? IsOptionalTarget;

	public SetVar? SetVar;

	public string? EdTidDescription;
}
