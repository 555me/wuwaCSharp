using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ReignsCheckSettle : ActionParams
{
	private IReignsCheckSettle Instance;

	public static ReignsCheckSettle Create(IReignsCheckSettle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ReignsCheckSettle
		{
			Instance = instance.Value
		};
	}
}
