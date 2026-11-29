using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonTipId : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipId Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static ICommonTipId Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipId? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonTipId
		{
			Instance = instance.Value
		};
	}
}
