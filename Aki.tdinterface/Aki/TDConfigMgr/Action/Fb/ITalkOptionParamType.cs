using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOptionParamType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionParamType Instance;

	public virtual ETalkOptionParamType Type => (ETalkOptionParamType)Instance.Type;

	public static ITalkOptionParamType Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionParamType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOptionParamType
		{
			Instance = instance.Value
		};
	}
}
