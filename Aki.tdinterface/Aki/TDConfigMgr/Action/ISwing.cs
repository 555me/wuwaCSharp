using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISwing : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISwing? FbInstance;

	protected new ISwing_SetValue? PocoInterface;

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

	public virtual string SwingDa
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SwingDa;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SwingDa;
		}
		set
		{
			GetOrCreatePoco().SwingDa = value;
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

	private ISwing_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISwing 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISwing_SetValue());
	}

	public static ISwing Create(Aki.TDConfigMgr.Action.Fb.ISwing? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISwing
		{
			FbInstance = instance
		};
	}

	public static ISwing CreateFromSetValue(ISwing_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISwing
		{
			PocoInterface = value
		};
	}

	public new ISwing_SetValue ToSetValue()
	{
		return new ISwing_SetValue
		{
			Type = Type,
			SwingDa = SwingDa,
			EntityId = EntityId
		};
	}
}
