using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonTipMissionComplete : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipMissionComplete Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidMainText => Instance.TidMainText;

	public virtual string TidSubText => Instance.TidSubText;

	public virtual string? EdTidMainText => null;

	public virtual string? EdTidSubText => null;

	public static ICommonTipMissionComplete Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipMissionComplete? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonTipMissionComplete
		{
			Instance = instance.Value
		};
	}
}
