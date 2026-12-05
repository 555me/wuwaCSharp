using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IWindProtagonistParkour5 : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IWindProtagonistParkour5? FbInstance;

	protected new IWindProtagonistParkour5_SetValue? PocoInterface;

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

	private IWindProtagonistParkour5_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWindProtagonistParkour5 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWindProtagonistParkour5_SetValue());
	}

	public static IWindProtagonistParkour5 Create(Aki.TDConfigMgr.Action.Fb.IWindProtagonistParkour5? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWindProtagonistParkour5
		{
			FbInstance = instance
		};
	}

	public static IWindProtagonistParkour5 CreateFromSetValue(IWindProtagonistParkour5_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWindProtagonistParkour5
		{
			PocoInterface = value
		};
	}

	public new IWindProtagonistParkour5_SetValue ToSetValue()
	{
		return new IWindProtagonistParkour5_SetValue
		{
			Type = Type
		};
	}
}
