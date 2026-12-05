using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelPortraitTransform
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPortraitTransform Instance;

	public virtual int? PosX
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.PosX;
		}
	}

	public virtual int? PosY
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.PosY;
		}
	}

	public virtual float? Scale
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.Scale;
		}
	}

	public static IVisualNovelPortraitTransform Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPortraitTransform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelPortraitTransform
		{
			Instance = instance.Value
		};
	}
}
