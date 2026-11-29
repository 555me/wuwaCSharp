using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INpcGroupSequencePlaySetting
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INpcGroupSequencePlaySetting Instance;

	public virtual string Mark => Instance.Mark;

	public virtual bool IsLoop => Instance.IsLoop;

	public virtual bool IsWaitCurrentSequenceFinish => Instance.IsWaitCurrentSequenceFinish;

	public static INpcGroupSequencePlaySetting Create(Aki.UniverseEditor.Interface.Fbs.Action.INpcGroupSequencePlaySetting? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcGroupSequencePlaySetting
		{
			Instance = instance.Value
		};
	}
}
