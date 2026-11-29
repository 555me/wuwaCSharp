using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICameraTransition : ILevelSequenceTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICameraTransition Instance;

	public override ELevelSequenceTransition Type => (ELevelSequenceTransition)Instance.Type;

	public override float? Duration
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

	public static ICameraTransition Create(Aki.UniverseEditor.Interface.Fbs.Action.ICameraTransition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICameraTransition
		{
			Instance = instance.Value
		};
	}
}
