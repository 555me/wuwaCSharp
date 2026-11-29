using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISitDown : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISitDown Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public virtual bool? OnlyAllowForwardStandUp
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.OnlyAllowForwardStandUp;
		}
	}

	public static ISitDown Create(Aki.UniverseEditor.Interface.Fbs.Action.ISitDown? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISitDown
		{
			Instance = instance.Value
		};
	}
}
