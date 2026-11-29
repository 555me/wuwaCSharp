using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhotoPosCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhotoPosCondition Instance;

	public virtual int RangeEntity => Instance.RangeEntity;

	public virtual string TidDescription => Instance.TidDescription;

	public virtual string? EdTidDescription => null;

	public static ITakePhotoPosCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhotoPosCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhotoPosCondition
		{
			Instance = instance.Value
		};
	}
}
