using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILevelSequenceTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILevelSequenceTransitionType Instance;

	public virtual ELevelSequenceTransition Type => (ELevelSequenceTransition)Instance.Type;

	public virtual float? Duration
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Duration;
		}
	}

	public static ILevelSequenceTransitionType Create(Aki.UniverseEditor.Interface.Fbs.Action.ILevelSequenceTransitionType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILevelSequenceTransitionType
		{
			Instance = instance.Value
		};
	}
}
