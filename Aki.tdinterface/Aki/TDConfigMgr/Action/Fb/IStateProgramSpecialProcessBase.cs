using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IStateProgramSpecialProcessBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IStateProgramSpecialProcessBase Instance;

	public virtual ELogicProgramSpecialProcess Type => (ELogicProgramSpecialProcess)Instance.Type;

	public static IStateProgramSpecialProcessBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IStateProgramSpecialProcessBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStateProgramSpecialProcessBase
		{
			Instance = instance.Value
		};
	}
}
