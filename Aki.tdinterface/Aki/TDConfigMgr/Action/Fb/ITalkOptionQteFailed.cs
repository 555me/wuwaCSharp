using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOptionQteFailed : ITalkOptionParamType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionQteFailed Instance;

	public override ETalkOptionParamType Type => (ETalkOptionParamType)Instance.Type;

	public static ITalkOptionQteFailed Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionQteFailed? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOptionQteFailed
		{
			Instance = instance.Value
		};
	}
}
