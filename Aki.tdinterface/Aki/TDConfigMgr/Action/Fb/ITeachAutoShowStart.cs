using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeachAutoShowStart : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeachAutoShowStart Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidMainText => Instance.TidMainText;

	public virtual string? EdTidMainText => null;

	public static ITeachAutoShowStart Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeachAutoShowStart? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeachAutoShowStart
		{
			Instance = instance.Value
		};
	}
}
