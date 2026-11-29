using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientExecEntityPrefabOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientExecEntityPrefabOption Instance;

	public virtual EClientExecEntityPrefabOption Type => (EClientExecEntityPrefabOption)Instance.Type;

	public static IClientExecEntityPrefabOption Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientExecEntityPrefabOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientExecEntityPrefabOption
		{
			Instance = instance.Value
		};
	}
}
