using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IWhiteCatWarning : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IWhiteCatWarning Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string WarningText => Instance.WarningText;

	public static IWhiteCatWarning Create(Aki.UniverseEditor.Interface.Fbs.Action.IWhiteCatWarning? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWhiteCatWarning
		{
			Instance = instance.Value
		};
	}
}
