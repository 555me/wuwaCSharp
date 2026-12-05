using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelRoleConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IVisualNovelRoleConfig? FbInstance;

	protected IVisualNovelRoleConfig_SetValue? PocoInterface;

	public virtual int? Expression
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Expression;
			}
			return PocoInterface?.Expression;
		}
		set
		{
			GetOrCreatePoco().Expression = value;
		}
	}

	public virtual EAvgVisualEffect? VisualEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VisualEffect;
			}
			return PocoInterface?.VisualEffect;
		}
		set
		{
			GetOrCreatePoco().VisualEffect = value;
		}
	}

	public virtual bool? HideAvatar
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HideAvatar;
			}
			return PocoInterface?.HideAvatar;
		}
		set
		{
			GetOrCreatePoco().HideAvatar = value;
		}
	}

	public virtual bool? HidePortrait
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HidePortrait;
			}
			return PocoInterface?.HidePortrait;
		}
		set
		{
			GetOrCreatePoco().HidePortrait = value;
		}
	}

	public virtual int? CustomLayer
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CustomLayer;
			}
			return PocoInterface?.CustomLayer;
		}
		set
		{
			GetOrCreatePoco().CustomLayer = value;
		}
	}

	private IVisualNovelRoleConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelRoleConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelRoleConfig_SetValue());
	}

	public static IVisualNovelRoleConfig Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelRoleConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelRoleConfig
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelRoleConfig CreateFromSetValue(IVisualNovelRoleConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelRoleConfig
		{
			PocoInterface = value
		};
	}

	public IVisualNovelRoleConfig_SetValue ToSetValue()
	{
		return new IVisualNovelRoleConfig_SetValue
		{
			Expression = Expression,
			VisualEffect = VisualEffect,
			HideAvatar = HideAvatar,
			HidePortrait = HidePortrait,
			CustomLayer = CustomLayer
		};
	}
}
