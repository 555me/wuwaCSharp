using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDreamlessWarning : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDreamlessWarning Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string WarningText => Instance.WarningText;

	public static IDreamlessWarning Create(Aki.UniverseEditor.Interface.Fbs.Action.IDreamlessWarning? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDreamlessWarning
		{
			Instance = instance.Value
		};
	}
}
