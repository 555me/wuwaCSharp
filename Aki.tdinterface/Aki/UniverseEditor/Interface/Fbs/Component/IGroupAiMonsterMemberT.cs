using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGroupAiMonsterMemberT
{
	public int EntityId { get; set; }

	public IPosAndRotT RelativeTransform { get; set; }

	public IGroupAiMonsterMemberActionTagAttachT ActionTagAttach { get; set; }

	public IGroupAiMonsterMemberT()
	{
		EntityId = 0;
		RelativeTransform = null;
		ActionTagAttach = null;
	}
}
