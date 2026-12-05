using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOptionQteSucceed : ITalkOptionParamType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionQteSucceed Instance;

	public override ETalkOptionParamType Type => (ETalkOptionParamType)Instance.Type;

	public static ITalkOptionQteSucceed Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionQteSucceed? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOptionQteSucceed
		{
			Instance = instance.Value
		};
	}
}
