using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILimitPlayerMove : ILimitPlayerOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILimitPlayerMove Instance;

	public override ELimitPlayOperation Type => (ELimitPlayOperation)Instance.Type;

	public virtual bool? IsOnlyForward
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsOnlyForward;
		}
	}

	public static ILimitPlayerMove Create(Aki.UniverseEditor.Interface.Fbs.Action.ILimitPlayerMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILimitPlayerMove
		{
			Instance = instance.Value
		};
	}
}
