using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISubScreenInitData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISubScreenInitData Instance;

	public virtual ESubScreenInitDataType Type => (ESubScreenInitDataType)Instance.Type;

	public virtual string SubScreenKey => Instance.SubScreenKey;

	public static ISubScreenInitData Create(Aki.UniverseEditor.Interface.Fbs.Action.ISubScreenInitData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISubScreenInitData
		{
			Instance = instance.Value
		};
	}
}
