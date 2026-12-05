using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDefaultLookAtType
{
	protected Aki.TDConfigMgr.Action.Fb.IDefaultLookAtType? FbInstance;

	protected IDefaultLookAtType_SetValue? PocoInterface;

	public virtual EDefaultLookAtType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDefaultLookAtType.LookAtBubbleEntity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDefaultLookAtType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDefaultLookAtType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDefaultLookAtType_SetValue());
	}

	public static IDefaultLookAtType Create(Aki.TDConfigMgr.Action.Fb.IDefaultLookAtType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDefaultLookAtType
		{
			FbInstance = instance
		};
	}

	public static IDefaultLookAtType CreateFromSetValue(IDefaultLookAtType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDefaultLookAtType
		{
			PocoInterface = value
		};
	}

	public IDefaultLookAtType_SetValue ToSetValue()
	{
		return new IDefaultLookAtType_SetValue
		{
			Type = Type
		};
	}
}
