using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISitOnGround : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISitOnGround? FbInstance;

	protected new ISitOnGround_SetValue? PocoInterface;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISitOnGround_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISitOnGround 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISitOnGround_SetValue());
	}

	public static ISitOnGround Create(Aki.TDConfigMgr.Action.Fb.ISitOnGround? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISitOnGround
		{
			FbInstance = instance
		};
	}

	public static ISitOnGround CreateFromSetValue(ISitOnGround_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISitOnGround
		{
			PocoInterface = value
		};
	}

	public new ISitOnGround_SetValue ToSetValue()
	{
		return new ISitOnGround_SetValue
		{
			Type = Type
		};
	}
}
