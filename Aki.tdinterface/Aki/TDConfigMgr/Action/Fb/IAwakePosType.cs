using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAwakePosType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAwakePosType Instance;

	public virtual EAwakePosType Type => (EAwakePosType)Instance.Type;

	public static IAwakePosType Create(Aki.UniverseEditor.Interface.Fbs.Action.IAwakePosType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAwakePosType
		{
			Instance = instance.Value
		};
	}
}
