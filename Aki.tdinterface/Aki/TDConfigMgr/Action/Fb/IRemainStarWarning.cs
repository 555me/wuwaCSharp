using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRemainStarWarning : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRemainStarWarning Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string WarningText => Instance.WarningText;

	public static IRemainStarWarning Create(Aki.UniverseEditor.Interface.Fbs.Action.IRemainStarWarning? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRemainStarWarning
		{
			Instance = instance.Value
		};
	}
}
