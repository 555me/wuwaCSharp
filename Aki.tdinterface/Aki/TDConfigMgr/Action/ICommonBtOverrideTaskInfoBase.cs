using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonBtOverrideTaskInfoBase
{
	protected Aki.TDConfigMgr.Action.Fb.ICommonBtOverrideTaskInfoBase? FbInstance;

	protected ICommonBtOverrideTaskInfoBase_SetValue? PocoInterface;

	public virtual ECommonBtPlaceholderTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECommonBtPlaceholderTargetType.Action;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICommonBtOverrideTaskInfoBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonBtOverrideTaskInfoBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonBtOverrideTaskInfoBase_SetValue());
	}

	public static ICommonBtOverrideTaskInfoBase Create(Aki.TDConfigMgr.Action.Fb.ICommonBtOverrideTaskInfoBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonBtOverrideTaskInfoBase
		{
			FbInstance = instance
		};
	}

	public static ICommonBtOverrideTaskInfoBase CreateFromSetValue(ICommonBtOverrideTaskInfoBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonBtOverrideTaskInfoBase
		{
			PocoInterface = value
		};
	}

	public ICommonBtOverrideTaskInfoBase_SetValue ToSetValue()
	{
		return new ICommonBtOverrideTaskInfoBase_SetValue
		{
			Type = Type
		};
	}
}
