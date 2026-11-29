using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelRoleConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelRoleConfig Instance;

	public virtual int? Expression
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Expression;
		}
	}

	public virtual EAvgVisualEffect? VisualEffect
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return (EAvgVisualEffect)Instance.VisualEffect;
		}
	}

	public virtual bool? HideAvatar
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.HideAvatar;
		}
	}

	public virtual bool? HidePortrait
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.HidePortrait;
		}
	}

	public virtual int? CustomLayer
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.CustomLayer;
		}
	}

	public static IVisualNovelRoleConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelRoleConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelRoleConfig
		{
			Instance = instance.Value
		};
	}
}
