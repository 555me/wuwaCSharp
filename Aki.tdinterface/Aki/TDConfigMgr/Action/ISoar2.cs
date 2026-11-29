using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISoar2 : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISoar2? FbInstance;

	protected new ISoar2_SetValue? PocoInterface;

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

	private ISoar2_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISoar2 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISoar2_SetValue());
	}

	public static ISoar2 Create(Aki.TDConfigMgr.Action.Fb.ISoar2? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISoar2
		{
			FbInstance = instance
		};
	}

	public static ISoar2 CreateFromSetValue(ISoar2_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISoar2
		{
			PocoInterface = value
		};
	}

	public new ISoar2_SetValue ToSetValue()
	{
		return new ISoar2_SetValue
		{
			Type = Type
		};
	}
}
