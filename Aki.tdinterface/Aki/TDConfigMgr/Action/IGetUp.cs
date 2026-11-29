using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGetUp : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IGetUp? FbInstance;

	protected new IGetUp_SetValue? PocoInterface;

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

	private IGetUp_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGetUp 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGetUp_SetValue());
	}

	public static IGetUp Create(Aki.TDConfigMgr.Action.Fb.IGetUp? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGetUp
		{
			FbInstance = instance
		};
	}

	public static IGetUp CreateFromSetValue(IGetUp_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGetUp
		{
			PocoInterface = value
		};
	}

	public new IGetUp_SetValue ToSetValue()
	{
		return new IGetUp_SetValue
		{
			Type = Type
		};
	}
}
