using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMontageId
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMontageId Instance;

	public virtual int MontageId => Instance.MontageId;

	public virtual bool? IsAbp
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsAbp;
		}
	}

	public static IMontageId Create(Aki.UniverseEditor.Interface.Fbs.Action.IMontageId? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMontageId
		{
			Instance = instance.Value
		};
	}
}
