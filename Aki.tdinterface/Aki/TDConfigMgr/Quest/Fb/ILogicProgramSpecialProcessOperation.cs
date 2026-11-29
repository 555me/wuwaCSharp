using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ILogicProgramSpecialProcessOperation
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ILogicProgramSpecialProcessOperation Instance;

	public virtual ELogicProgramSpecialProcess Type => (ELogicProgramSpecialProcess)Instance.Type;

	public static ILogicProgramSpecialProcessOperation Create(Aki.UniverseEditor.Interface.Fbs.Quest.ILogicProgramSpecialProcessOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILogicProgramSpecialProcessOperation
		{
			Instance = instance.Value
		};
	}
}
