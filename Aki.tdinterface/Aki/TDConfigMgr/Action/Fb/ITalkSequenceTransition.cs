using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkSequenceTransition
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkSequenceTransition Instance;

	public virtual string OptionText => Instance.OptionText;

	public virtual string OptionTextKey => Instance.OptionTextKey;

	public virtual int NextSequenceIndex => Instance.NextSequenceIndex;

	public static ITalkSequenceTransition Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkSequenceTransition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkSequenceTransition
		{
			Instance = instance.Value
		};
	}
}
