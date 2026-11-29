using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOptionQteSucceedDelayExec : ITalkOptionParamType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionQteSucceedDelayExec Instance;

	public override ETalkOptionParamType Type => (ETalkOptionParamType)Instance.Type;

	public static ITalkOptionQteSucceedDelayExec Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionQteSucceedDelayExec? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOptionQteSucceedDelayExec
		{
			Instance = instance.Value
		};
	}
}
