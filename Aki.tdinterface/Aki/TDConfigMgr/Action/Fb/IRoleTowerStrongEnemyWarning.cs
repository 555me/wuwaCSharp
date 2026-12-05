using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRoleTowerStrongEnemyWarning : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRoleTowerStrongEnemyWarning Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidMainText => Instance.TidMainText;

	public virtual string? EdTidMainText => null;

	public static IRoleTowerStrongEnemyWarning Create(Aki.UniverseEditor.Interface.Fbs.Action.IRoleTowerStrongEnemyWarning? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleTowerStrongEnemyWarning
		{
			Instance = instance.Value
		};
	}
}
