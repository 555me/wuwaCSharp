using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILongPressInteractStyleConfigTimeBackInteract : ILongPressInteractStyleConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILongPressInteractStyleConfigTimeBackInteract Instance;

	public override ELongPressInteractStyle Type => (ELongPressInteractStyle)Instance.Type;

	public virtual string? TidContent => Instance.TidContent;

	public virtual float? StartProgress
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.StartProgress;
		}
	}

	public virtual string? EdTidContent => null;

	public static ILongPressInteractStyleConfigTimeBackInteract Create(Aki.UniverseEditor.Interface.Fbs.Action.ILongPressInteractStyleConfigTimeBackInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILongPressInteractStyleConfigTimeBackInteract
		{
			Instance = instance.Value
		};
	}
}
