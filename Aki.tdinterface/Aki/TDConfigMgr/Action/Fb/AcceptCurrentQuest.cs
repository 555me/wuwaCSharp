using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AcceptCurrentQuest : ActionParams
{
	private IAcceptCurrentQuest Instance;

	public static AcceptCurrentQuest Create(IAcceptCurrentQuest? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AcceptCurrentQuest
		{
			Instance = instance.Value
		};
	}
}
