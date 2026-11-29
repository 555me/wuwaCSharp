using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IWindProtagonistParkour4 : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IWindProtagonistParkour4? FbInstance;

	protected new IWindProtagonistParkour4_SetValue? PocoInterface;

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

	private IWindProtagonistParkour4_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWindProtagonistParkour4 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWindProtagonistParkour4_SetValue());
	}

	public static IWindProtagonistParkour4 Create(Aki.TDConfigMgr.Action.Fb.IWindProtagonistParkour4? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWindProtagonistParkour4
		{
			FbInstance = instance
		};
	}

	public static IWindProtagonistParkour4 CreateFromSetValue(IWindProtagonistParkour4_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWindProtagonistParkour4
		{
			PocoInterface = value
		};
	}

	public new IWindProtagonistParkour4_SetValue ToSetValue()
	{
		return new IWindProtagonistParkour4_SetValue
		{
			Type = Type
		};
	}
}
