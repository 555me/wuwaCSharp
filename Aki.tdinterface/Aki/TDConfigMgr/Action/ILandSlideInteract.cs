using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILandSlideInteract : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.ILandSlideInteract? FbInstance;

	protected new ILandSlideInteract_SetValue? PocoInterface;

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

	private ILandSlideInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILandSlideInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILandSlideInteract_SetValue());
	}

	public static ILandSlideInteract Create(Aki.TDConfigMgr.Action.Fb.ILandSlideInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILandSlideInteract
		{
			FbInstance = instance
		};
	}

	public static ILandSlideInteract CreateFromSetValue(ILandSlideInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILandSlideInteract
		{
			PocoInterface = value
		};
	}

	public new ILandSlideInteract_SetValue ToSetValue()
	{
		return new ILandSlideInteract_SetValue
		{
			Type = Type
		};
	}
}
