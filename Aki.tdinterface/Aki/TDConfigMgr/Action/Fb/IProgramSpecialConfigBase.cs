using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IProgramSpecialConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IProgramSpecialConfigBase Instance;

	public virtual EPlayMovieProgramSpecialConfigType Type => (EPlayMovieProgramSpecialConfigType)Instance.Type;

	public static IProgramSpecialConfigBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IProgramSpecialConfigBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IProgramSpecialConfigBase
		{
			Instance = instance.Value
		};
	}
}
