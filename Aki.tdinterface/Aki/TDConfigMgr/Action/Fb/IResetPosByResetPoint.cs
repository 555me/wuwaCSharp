using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IResetPosByResetPoint : IResetPosType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IResetPosByResetPoint Instance;

	public override EResetPosType Type => (EResetPosType)Instance.Type;

	public static IResetPosByResetPoint Create(Aki.UniverseEditor.Interface.Fbs.Action.IResetPosByResetPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IResetPosByResetPoint
		{
			Instance = instance.Value
		};
	}
}
