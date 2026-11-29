using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IResetPosType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IResetPosType Instance;

	public virtual EResetPosType Type => (EResetPosType)Instance.Type;

	public static IResetPosType Create(Aki.UniverseEditor.Interface.Fbs.Action.IResetPosType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IResetPosType
		{
			Instance = instance.Value
		};
	}
}
