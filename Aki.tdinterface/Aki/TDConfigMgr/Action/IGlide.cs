using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGlide : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IGlide? FbInstance;

	protected new IGlide_SetValue? PocoInterface;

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

	private IGlide_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGlide 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGlide_SetValue());
	}

	public static IGlide Create(Aki.TDConfigMgr.Action.Fb.IGlide? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGlide
		{
			FbInstance = instance
		};
	}

	public static IGlide CreateFromSetValue(IGlide_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGlide
		{
			PocoInterface = value
		};
	}

	public new IGlide_SetValue ToSetValue()
	{
		return new IGlide_SetValue
		{
			Type = Type
		};
	}
}
