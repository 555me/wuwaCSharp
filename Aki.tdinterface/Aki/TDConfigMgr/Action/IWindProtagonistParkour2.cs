using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IWindProtagonistParkour2 : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IWindProtagonistParkour2? FbInstance;

	protected new IWindProtagonistParkour2_SetValue? PocoInterface;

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

	private IWindProtagonistParkour2_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWindProtagonistParkour2 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWindProtagonistParkour2_SetValue());
	}

	public static IWindProtagonistParkour2 Create(Aki.TDConfigMgr.Action.Fb.IWindProtagonistParkour2? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWindProtagonistParkour2
		{
			FbInstance = instance
		};
	}

	public static IWindProtagonistParkour2 CreateFromSetValue(IWindProtagonistParkour2_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWindProtagonistParkour2
		{
			PocoInterface = value
		};
	}

	public new IWindProtagonistParkour2_SetValue ToSetValue()
	{
		return new IWindProtagonistParkour2_SetValue
		{
			Type = Type
		};
	}
}
