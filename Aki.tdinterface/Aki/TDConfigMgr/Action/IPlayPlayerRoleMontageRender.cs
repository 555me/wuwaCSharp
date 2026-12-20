using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayPlayerRoleMontageRender
{
	protected Aki.TDConfigMgr.Action.Fb.IPlayPlayerRoleMontageRender? FbInstance;

	protected IPlayPlayerRoleMontageRender_SetValue? PocoInterface;

	public virtual IRenderPlayerRoleMontageControl Config
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Config;
			}
			return PocoInterface?.Config;
		}
		set
		{
			GetOrCreatePoco().Config = value;
		}
	}

	private IPlayPlayerRoleMontageRender_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPlayPlayerRoleMontageRender_SetValue());
	}

	public static IPlayPlayerRoleMontageRender Create(Aki.TDConfigMgr.Action.Fb.IPlayPlayerRoleMontageRender? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayPlayerRoleMontageRender
		{
			FbInstance = instance
		};
	}

	public static IPlayPlayerRoleMontageRender CreateFromSetValue(IPlayPlayerRoleMontageRender_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayPlayerRoleMontageRender
		{
			PocoInterface = value
		};
	}

	public IPlayPlayerRoleMontageRender_SetValue ToSetValue()
	{
		return new IPlayPlayerRoleMontageRender_SetValue
		{
			Config = Config
		};
	}
}
