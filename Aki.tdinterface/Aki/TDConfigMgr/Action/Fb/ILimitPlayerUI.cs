using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILimitPlayerUI : ILimitPlayerOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILimitPlayerUI Instance;

	public override ELimitPlayOperation Type => (ELimitPlayOperation)Instance.Type;

	public static ILimitPlayerUI Create(Aki.UniverseEditor.Interface.Fbs.Action.ILimitPlayerUI? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILimitPlayerUI
		{
			Instance = instance.Value
		};
	}
}
