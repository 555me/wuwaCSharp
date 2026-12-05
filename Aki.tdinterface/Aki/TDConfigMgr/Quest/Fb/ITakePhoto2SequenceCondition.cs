using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2SequenceCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2SequenceCondition Instance;

	public virtual string SequencePath => Instance.SequencePath;

	public static ITakePhoto2SequenceCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2SequenceCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2SequenceCondition
		{
			Instance = instance.Value
		};
	}
}
