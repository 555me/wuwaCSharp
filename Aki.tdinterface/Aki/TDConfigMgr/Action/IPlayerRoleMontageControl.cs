using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayerRoleMontageControl
{
	protected Aki.TDConfigMgr.Action.Fb.IPlayerRoleMontageControl? FbInstance;

	protected IPlayerRoleMontageControl_SetValue? PocoInterface;

	public virtual EPlayerRoleMontageControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPlayerRoleMontageControlType.Play;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPlayerRoleMontageControl_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPlayerRoleMontageControl_SetValue());
	}

	public static IPlayerRoleMontageControl Create(Aki.TDConfigMgr.Action.Fb.IPlayerRoleMontageControl? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayerRoleMontageControl
		{
			FbInstance = instance
		};
	}

	public static IPlayerRoleMontageControl CreateFromSetValue(IPlayerRoleMontageControl_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayerRoleMontageControl
		{
			PocoInterface = value
		};
	}

	public IPlayerRoleMontageControl_SetValue ToSetValue()
	{
		return new IPlayerRoleMontageControl_SetValue
		{
			Type = Type
		};
	}
}
