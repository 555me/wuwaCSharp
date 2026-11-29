using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHeadStyleWarning : IHeadStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHeadStyleWarning Instance;

	public override EHeadStyle Type => (EHeadStyle)Instance.Type;

	public static IHeadStyleWarning Create(Aki.UniverseEditor.Interface.Fbs.Action.IHeadStyleWarning? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHeadStyleWarning
		{
			Instance = instance.Value
		};
	}
}
