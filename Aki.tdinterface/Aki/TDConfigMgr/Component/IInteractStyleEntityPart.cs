using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInteractStyleEntityPart : IInteractStyleBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IInteractStyleEntityPart? FbInstance;

	protected new IInteractStyleEntityPart_SetValue? PocoInterface;

	public override EInteractStyleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractStyleType.Panorama;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IInteractEntityPartBindBase Bind
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Bind;
			}
			return PocoInterface?.Bind;
		}
		set
		{
			GetOrCreatePoco().Bind = value;
		}
	}

	public virtual float ShowAngle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowAngle;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.ShowAngle;
		}
		set
		{
			GetOrCreatePoco().ShowAngle = value;
		}
	}

	public virtual float TriggerAngle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TriggerAngle;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TriggerAngle;
		}
		set
		{
			GetOrCreatePoco().TriggerAngle = value;
		}
	}

	private IInteractStyleEntityPart_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractStyleEntityPart 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractStyleEntityPart_SetValue());
	}

	public static IInteractStyleEntityPart Create(Aki.TDConfigMgr.Component.Fb.IInteractStyleEntityPart? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractStyleEntityPart
		{
			FbInstance = instance
		};
	}

	public static IInteractStyleEntityPart CreateFromSetValue(IInteractStyleEntityPart_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractStyleEntityPart
		{
			PocoInterface = value
		};
	}

	public new IInteractStyleEntityPart_SetValue ToSetValue()
	{
		return new IInteractStyleEntityPart_SetValue
		{
			Type = Type,
			Bind = Bind,
			ShowAngle = ShowAngle,
			TriggerAngle = TriggerAngle
		};
	}
}
