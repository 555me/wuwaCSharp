using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBlackCatWarning : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBlackCatWarning Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string WarningText => Instance.WarningText;

	public static IBlackCatWarning Create(Aki.UniverseEditor.Interface.Fbs.Action.IBlackCatWarning? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBlackCatWarning
		{
			Instance = instance.Value
		};
	}
}
