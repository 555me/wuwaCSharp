using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISunPalaceInteract : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISunPalaceInteract? FbInstance;

	protected new ISunPalaceInteract_SetValue? PocoInterface;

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

	private ISunPalaceInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISunPalaceInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISunPalaceInteract_SetValue());
	}

	public static ISunPalaceInteract Create(Aki.TDConfigMgr.Action.Fb.ISunPalaceInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISunPalaceInteract
		{
			FbInstance = instance
		};
	}

	public static ISunPalaceInteract CreateFromSetValue(ISunPalaceInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISunPalaceInteract
		{
			PocoInterface = value
		};
	}

	public new ISunPalaceInteract_SetValue ToSetValue()
	{
		return new ISunPalaceInteract_SetValue
		{
			Type = Type
		};
	}
}
