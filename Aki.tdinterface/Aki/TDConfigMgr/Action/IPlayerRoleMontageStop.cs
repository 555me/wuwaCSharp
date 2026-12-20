using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayerRoleMontageStop : IPlayerRoleMontageControl
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayerRoleMontageStop? FbInstance;

	protected new IPlayerRoleMontageStop_SetValue? PocoInterface;

	public override EPlayerRoleMontageControlType Type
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

	private IPlayerRoleMontageStop_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPlayerRoleMontageStop_SetValue());
	}

	public static IPlayerRoleMontageStop Create(Aki.TDConfigMgr.Action.Fb.IPlayerRoleMontageStop? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayerRoleMontageStop
		{
			FbInstance = instance
		};
	}

	public static IPlayerRoleMontageStop CreateFromSetValue(IPlayerRoleMontageStop_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayerRoleMontageStop
		{
			PocoInterface = value
		};
	}

	public new IPlayerRoleMontageStop_SetValue ToSetValue()
	{
		return new IPlayerRoleMontageStop_SetValue
		{
			Type = Type
		};
	}
}
