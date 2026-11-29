using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2TargetPlayMontageCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2TargetPlayMontageCondition Instance;

	public virtual string MontagePath => Instance.MontagePath;

	public static ITakePhoto2TargetPlayMontageCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2TargetPlayMontageCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2TargetPlayMontageCondition
		{
			Instance = instance.Value
		};
	}
}
