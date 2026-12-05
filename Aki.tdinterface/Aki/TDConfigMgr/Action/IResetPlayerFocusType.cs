using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IResetPlayerFocusType
{
	protected Aki.TDConfigMgr.Action.Fb.IResetPlayerFocusType? FbInstance;

	protected IResetPlayerFocusType_SetValue? PocoInterface;

	public virtual EResetPlayerFocusType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EResetPlayerFocusType.ResetToDefaultDirection;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IResetPlayerFocusType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IResetPlayerFocusType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IResetPlayerFocusType_SetValue());
	}

	public static IResetPlayerFocusType Create(Aki.TDConfigMgr.Action.Fb.IResetPlayerFocusType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IResetPlayerFocusType
		{
			FbInstance = instance
		};
	}

	public static IResetPlayerFocusType CreateFromSetValue(IResetPlayerFocusType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IResetPlayerFocusType
		{
			PocoInterface = value
		};
	}

	public IResetPlayerFocusType_SetValue ToSetValue()
	{
		return new IResetPlayerFocusType_SetValue
		{
			Type = Type
		};
	}
}
