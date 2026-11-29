using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRenderFlowerBridge : IRenderSpecifiedRangeType
{
	protected new Aki.TDConfigMgr.Component.Fb.IRenderFlowerBridge? FbInstance;

	protected new IRenderFlowerBridge_SetValue? PocoInterface;

	public override ERenderSpecifiedRangeType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERenderSpecifiedRangeType.FlowerBridge;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Radius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Radius;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Radius;
		}
		set
		{
			GetOrCreatePoco().Radius = value;
		}
	}

	public virtual ITargetEntityType CenterTarget
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CenterTarget;
			}
			return PocoInterface?.CenterTarget;
		}
		set
		{
			GetOrCreatePoco().CenterTarget = value;
		}
	}

	public virtual string AkEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AkEvent;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.AkEvent;
		}
		set
		{
			GetOrCreatePoco().AkEvent = value;
		}
	}

	private IRenderFlowerBridge_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRenderFlowerBridge 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRenderFlowerBridge_SetValue());
	}

	public static IRenderFlowerBridge Create(Aki.TDConfigMgr.Component.Fb.IRenderFlowerBridge? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRenderFlowerBridge
		{
			FbInstance = instance
		};
	}

	public static IRenderFlowerBridge CreateFromSetValue(IRenderFlowerBridge_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRenderFlowerBridge
		{
			PocoInterface = value
		};
	}

	public new IRenderFlowerBridge_SetValue ToSetValue()
	{
		return new IRenderFlowerBridge_SetValue
		{
			Type = Type,
			Radius = Radius,
			CenterTarget = CenterTarget,
			AkEvent = AkEvent
		};
	}
}
