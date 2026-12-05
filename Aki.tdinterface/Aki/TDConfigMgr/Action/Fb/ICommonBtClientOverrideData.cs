using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonBtClientOverrideData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonBtClientOverrideData Instance;

	public virtual int TaskId => Instance.TaskId;

	public virtual string Data => Instance.Data;

	public static ICommonBtClientOverrideData Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonBtClientOverrideData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonBtClientOverrideData
		{
			Instance = instance.Value
		};
	}
}
