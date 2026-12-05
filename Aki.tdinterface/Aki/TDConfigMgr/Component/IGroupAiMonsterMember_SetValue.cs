using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IGroupAiMonsterMember_SetValue
{
	public int EntityId;

	public PosAndRot RelativeTransform;

	public IGroupAiMonsterMemberActionTagAttach? ActionTagAttach;
}
