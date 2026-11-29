using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2TargetAnsTagCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2TargetAnsTagCondition Instance;

	public virtual string MontageTag => Instance.MontageTag;

	public static ITakePhoto2TargetAnsTagCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2TargetAnsTagCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2TargetAnsTagCondition
		{
			Instance = instance.Value
		};
	}
}
