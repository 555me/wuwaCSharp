using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeachAutoShowEnd : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeachAutoShowEnd Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidMainText => Instance.TidMainText;

	public virtual string? EdTidMainText => null;

	public static ITeachAutoShowEnd Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeachAutoShowEnd? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeachAutoShowEnd
		{
			Instance = instance.Value
		};
	}
}
