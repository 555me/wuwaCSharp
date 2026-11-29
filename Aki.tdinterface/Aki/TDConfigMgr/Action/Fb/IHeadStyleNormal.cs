using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHeadStyleNormal : IHeadStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHeadStyleNormal Instance;

	public override EHeadStyle Type => (EHeadStyle)Instance.Type;

	public virtual int WhoId => Instance.WhoId;

	public static IHeadStyleNormal Create(Aki.UniverseEditor.Interface.Fbs.Action.IHeadStyleNormal? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHeadStyleNormal
		{
			Instance = instance.Value
		};
	}
}
