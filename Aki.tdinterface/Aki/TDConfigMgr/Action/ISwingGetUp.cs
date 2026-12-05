using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISwingGetUp : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISwingGetUp? FbInstance;

	protected new ISwingGetUp_SetValue? PocoInterface;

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

	private ISwingGetUp_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISwingGetUp 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISwingGetUp_SetValue());
	}

	public static ISwingGetUp Create(Aki.TDConfigMgr.Action.Fb.ISwingGetUp? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISwingGetUp
		{
			FbInstance = instance
		};
	}

	public static ISwingGetUp CreateFromSetValue(ISwingGetUp_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISwingGetUp
		{
			PocoInterface = value
		};
	}

	public new ISwingGetUp_SetValue ToSetValue()
	{
		return new ISwingGetUp_SetValue
		{
			Type = Type
		};
	}
}
