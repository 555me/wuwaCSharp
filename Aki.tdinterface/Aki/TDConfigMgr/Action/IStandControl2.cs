using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IStandControl2 : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IStandControl2? FbInstance;

	protected new IStandControl2_SetValue? PocoInterface;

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

	private IStandControl2_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStandControl2 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStandControl2_SetValue());
	}

	public static IStandControl2 Create(Aki.TDConfigMgr.Action.Fb.IStandControl2? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStandControl2
		{
			FbInstance = instance
		};
	}

	public static IStandControl2 CreateFromSetValue(IStandControl2_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStandControl2
		{
			PocoInterface = value
		};
	}

	public new IStandControl2_SetValue ToSetValue()
	{
		return new IStandControl2_SetValue
		{
			Type = Type
		};
	}
}
