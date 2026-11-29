using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPhotographPlayerPerform
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPhotographPlayerPerform Instance;

	public virtual int? MontageId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.MontageId;
		}
	}

	public virtual int? FaceId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.FaceId;
		}
	}

	public static IPhotographPlayerPerform Create(Aki.UniverseEditor.Interface.Fbs.Action.IPhotographPlayerPerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPhotographPlayerPerform
		{
			Instance = instance.Value
		};
	}
}
