using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMotorEnterSlide : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMotorEnterSlide? FbInstance;

	protected new IMotorEnterSlide_SetValue? PocoInterface;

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

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual EMotorEnterSlideMode? EnterMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnterMode;
			}
			return PocoInterface?.EnterMode;
		}
		set
		{
			GetOrCreatePoco().EnterMode = value;
		}
	}

	private IMotorEnterSlide_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorEnterSlide 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorEnterSlide_SetValue());
	}

	public static IMotorEnterSlide Create(Aki.TDConfigMgr.Action.Fb.IMotorEnterSlide? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorEnterSlide
		{
			FbInstance = instance
		};
	}

	public static IMotorEnterSlide CreateFromSetValue(IMotorEnterSlide_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorEnterSlide
		{
			PocoInterface = value
		};
	}

	public new IMotorEnterSlide_SetValue ToSetValue()
	{
		return new IMotorEnterSlide_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			EnterMode = EnterMode
		};
	}
}
