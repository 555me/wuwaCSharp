using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILimitPlayerAction : ILimitPlayerOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILimitPlayerAction Instance;

	public override ELimitPlayOperation Type => (ELimitPlayOperation)Instance.Type;

	public static ILimitPlayerAction Create(Aki.UniverseEditor.Interface.Fbs.Action.ILimitPlayerAction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILimitPlayerAction
		{
			Instance = instance.Value
		};
	}
}
