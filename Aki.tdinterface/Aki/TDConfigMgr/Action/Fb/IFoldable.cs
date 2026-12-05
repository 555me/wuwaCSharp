using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFoldable
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFoldable Instance;

	public virtual bool? _Folded
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance._Folded;
		}
	}

	public static IFoldable Create(Aki.UniverseEditor.Interface.Fbs.Action.IFoldable? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFoldable
		{
			Instance = instance.Value
		};
	}
}
