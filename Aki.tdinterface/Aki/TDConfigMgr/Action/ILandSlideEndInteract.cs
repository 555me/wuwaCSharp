using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILandSlideEndInteract : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.ILandSlideEndInteract? FbInstance;

	protected new ILandSlideEndInteract_SetValue? PocoInterface;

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

	private ILandSlideEndInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILandSlideEndInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILandSlideEndInteract_SetValue());
	}

	public static ILandSlideEndInteract Create(Aki.TDConfigMgr.Action.Fb.ILandSlideEndInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILandSlideEndInteract
		{
			FbInstance = instance
		};
	}

	public static ILandSlideEndInteract CreateFromSetValue(ILandSlideEndInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILandSlideEndInteract
		{
			PocoInterface = value
		};
	}

	public new ILandSlideEndInteract_SetValue ToSetValue()
	{
		return new ILandSlideEndInteract_SetValue
		{
			Type = Type
		};
	}
}
