using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INightmareSpawnPointTip : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INightmareSpawnPointTip Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidMainText => Instance.TidMainText;

	public virtual string TidSubText => Instance.TidSubText;

	public virtual string? EdTidMainText => null;

	public virtual string? EdTidSubText => null;

	public static INightmareSpawnPointTip Create(Aki.UniverseEditor.Interface.Fbs.Action.INightmareSpawnPointTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INightmareSpawnPointTip
		{
			Instance = instance.Value
		};
	}
}
