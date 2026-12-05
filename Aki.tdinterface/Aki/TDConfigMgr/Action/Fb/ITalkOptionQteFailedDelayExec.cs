using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOptionQteFailedDelayExec : ITalkOptionParamType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionQteFailedDelayExec Instance;

	public override ETalkOptionParamType Type => (ETalkOptionParamType)Instance.Type;

	public static ITalkOptionQteFailedDelayExec Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionQteFailedDelayExec? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOptionQteFailedDelayExec
		{
			Instance = instance.Value
		};
	}
}
