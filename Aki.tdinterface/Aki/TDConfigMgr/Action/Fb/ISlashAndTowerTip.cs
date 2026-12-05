using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISlashAndTowerTip : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISlashAndTowerTip Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string WarningText => Instance.WarningText;

	public static ISlashAndTowerTip Create(Aki.UniverseEditor.Interface.Fbs.Action.ISlashAndTowerTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISlashAndTowerTip
		{
			Instance = instance.Value
		};
	}
}
