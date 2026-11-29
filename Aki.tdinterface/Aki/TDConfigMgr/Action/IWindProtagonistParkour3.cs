using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IWindProtagonistParkour3 : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IWindProtagonistParkour3? FbInstance;

	protected new IWindProtagonistParkour3_SetValue? PocoInterface;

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

	private IWindProtagonistParkour3_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWindProtagonistParkour3 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWindProtagonistParkour3_SetValue());
	}

	public static IWindProtagonistParkour3 Create(Aki.TDConfigMgr.Action.Fb.IWindProtagonistParkour3? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWindProtagonistParkour3
		{
			FbInstance = instance
		};
	}

	public static IWindProtagonistParkour3 CreateFromSetValue(IWindProtagonistParkour3_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWindProtagonistParkour3
		{
			PocoInterface = value
		};
	}

	public new IWindProtagonistParkour3_SetValue ToSetValue()
	{
		return new IWindProtagonistParkour3_SetValue
		{
			Type = Type
		};
	}
}
