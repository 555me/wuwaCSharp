using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRecallConditionBase
{
	protected Aki.TDConfigMgr.Quest.Fb.IRecallConditionBase? FbInstance;

	protected IRecallConditionBase_SetValue? PocoInterface;

	public virtual ERecallConditionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERecallConditionType.ByEntityType;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ERecallOperation Operation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Operation;
			}
			if (PocoInterface == null)
			{
				return ERecallOperation.Include;
			}
			return PocoInterface.Operation;
		}
		set
		{
			GetOrCreatePoco().Operation = value;
		}
	}

	private IRecallConditionBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRecallConditionBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRecallConditionBase_SetValue());
	}

	public static IRecallConditionBase Create(Aki.TDConfigMgr.Quest.Fb.IRecallConditionBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRecallConditionBase
		{
			FbInstance = instance
		};
	}

	public static IRecallConditionBase CreateFromSetValue(IRecallConditionBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRecallConditionBase
		{
			PocoInterface = value
		};
	}

	public IRecallConditionBase_SetValue ToSetValue()
	{
		return new IRecallConditionBase_SetValue
		{
			Type = Type,
			Operation = Operation
		};
	}
}
