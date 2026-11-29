using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPunishReport : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPunishReport Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string MainText => Instance.MainText;

	public virtual string SubText => Instance.SubText;

	public virtual EPunishReportShowType? ShowType
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EPunishReportShowType)Instance.ShowType;
		}
	}

	public static IPunishReport Create(Aki.UniverseEditor.Interface.Fbs.Action.IPunishReport? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPunishReport
		{
			Instance = instance.Value
		};
	}
}
