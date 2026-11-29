using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IWindProtagonistParkour1 : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IWindProtagonistParkour1? FbInstance;

	protected new IWindProtagonistParkour1_SetValue? PocoInterface;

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

	private IWindProtagonistParkour1_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWindProtagonistParkour1 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWindProtagonistParkour1_SetValue());
	}

	public static IWindProtagonistParkour1 Create(Aki.TDConfigMgr.Action.Fb.IWindProtagonistParkour1? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWindProtagonistParkour1
		{
			FbInstance = instance
		};
	}

	public static IWindProtagonistParkour1 CreateFromSetValue(IWindProtagonistParkour1_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWindProtagonistParkour1
		{
			PocoInterface = value
		};
	}

	public new IWindProtagonistParkour1_SetValue ToSetValue()
	{
		return new IWindProtagonistParkour1_SetValue
		{
			Type = Type
		};
	}
}
