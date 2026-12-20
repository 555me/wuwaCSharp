using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRandomEventStartTip : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRandomEventStartTip Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual ERandomEventType EventType => (ERandomEventType)Instance.EventType;

	public virtual string TidTitleText => Instance.TidTitleText;

	public virtual string? EdTidTitleText => null;

	public static IRandomEventStartTip Create(Aki.UniverseEditor.Interface.Fbs.Action.IRandomEventStartTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRandomEventStartTip
		{
			Instance = instance.Value
		};
	}
}
