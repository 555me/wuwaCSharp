using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISplineMoveTargetType
{
	protected Aki.TDConfigMgr.Action.Fb.ISplineMoveTargetType? FbInstance;

	protected ISplineMoveTargetType_SetValue? PocoInterface;

	public virtual ESplineMoveTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESplineMoveTargetType.Entity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISplineMoveTargetType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISplineMoveTargetType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISplineMoveTargetType_SetValue());
	}

	public static ISplineMoveTargetType Create(Aki.TDConfigMgr.Action.Fb.ISplineMoveTargetType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISplineMoveTargetType
		{
			FbInstance = instance
		};
	}

	public static ISplineMoveTargetType CreateFromSetValue(ISplineMoveTargetType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISplineMoveTargetType
		{
			PocoInterface = value
		};
	}

	public ISplineMoveTargetType_SetValue ToSetValue()
	{
		return new ISplineMoveTargetType_SetValue
		{
			Type = Type
		};
	}
}
