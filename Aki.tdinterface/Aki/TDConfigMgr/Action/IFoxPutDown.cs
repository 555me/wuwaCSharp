using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFoxPutDown : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFoxPutDown? FbInstance;

	protected new IFoxPutDown_SetValue? PocoInterface;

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

	private IFoxPutDown_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFoxPutDown 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFoxPutDown_SetValue());
	}

	public static IFoxPutDown Create(Aki.TDConfigMgr.Action.Fb.IFoxPutDown? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFoxPutDown
		{
			FbInstance = instance
		};
	}

	public static IFoxPutDown CreateFromSetValue(IFoxPutDown_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFoxPutDown
		{
			PocoInterface = value
		};
	}

	public new IFoxPutDown_SetValue ToSetValue()
	{
		return new IFoxPutDown_SetValue
		{
			Type = Type
		};
	}
}
