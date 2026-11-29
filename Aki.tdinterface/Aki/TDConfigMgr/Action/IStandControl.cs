using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IStandControl : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IStandControl? FbInstance;

	protected new IStandControl_SetValue? PocoInterface;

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

	private IStandControl_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStandControl 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStandControl_SetValue());
	}

	public static IStandControl Create(Aki.TDConfigMgr.Action.Fb.IStandControl? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStandControl
		{
			FbInstance = instance
		};
	}

	public static IStandControl CreateFromSetValue(IStandControl_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStandControl
		{
			PocoInterface = value
		};
	}

	public new IStandControl_SetValue ToSetValue()
	{
		return new IStandControl_SetValue
		{
			Type = Type
		};
	}
}
