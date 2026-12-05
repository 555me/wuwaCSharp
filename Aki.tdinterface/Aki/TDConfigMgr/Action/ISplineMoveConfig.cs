using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISplineMoveConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ISplineMoveConfig? FbInstance;

	protected ISplineMoveConfig_SetValue? PocoInterface;

	public virtual ESplineMoveConfigType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESplineMoveConfigType.Open;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ITargetEntityType Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			return PocoInterface?.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	public virtual int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	private ISplineMoveConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISplineMoveConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISplineMoveConfig_SetValue());
	}

	public static ISplineMoveConfig Create(Aki.TDConfigMgr.Action.Fb.ISplineMoveConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISplineMoveConfig
		{
			FbInstance = instance
		};
	}

	public static ISplineMoveConfig CreateFromSetValue(ISplineMoveConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISplineMoveConfig
		{
			PocoInterface = value
		};
	}

	public ISplineMoveConfig_SetValue ToSetValue()
	{
		return new ISplineMoveConfig_SetValue
		{
			Type = Type,
			Target = Target,
			SplineEntityId = SplineEntityId
		};
	}
}
