using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DarkTideSwitchStage : ActionParams
{
	private IDarkTideSwitchStage Instance;

	public virtual int StageId => Instance.StageId;

	public static DarkTideSwitchStage Create(IDarkTideSwitchStage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DarkTideSwitchStage
		{
			Instance = instance.Value
		};
	}
}
