using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRecallConditionByEntityType : IRecallConditionBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRecallConditionByEntityType? FbInstance;

	protected new IRecallConditionByEntityType_SetValue? PocoInterface;

	public override ERecallConditionType Type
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

	public override ERecallOperation Operation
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

	public virtual List<string> EntityTypes
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityTypes;
			}
			return PocoInterface?.EntityTypes;
		}
		set
		{
			GetOrCreatePoco().EntityTypes = value;
		}
	}

	public virtual List<int> AreaIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AreaIds;
			}
			return PocoInterface?.AreaIds;
		}
		set
		{
			GetOrCreatePoco().AreaIds = value;
		}
	}

	private IRecallConditionByEntityType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRecallConditionByEntityType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRecallConditionByEntityType_SetValue());
	}

	public static IRecallConditionByEntityType Create(Aki.TDConfigMgr.Quest.Fb.IRecallConditionByEntityType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRecallConditionByEntityType
		{
			FbInstance = instance
		};
	}

	public static IRecallConditionByEntityType CreateFromSetValue(IRecallConditionByEntityType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRecallConditionByEntityType
		{
			PocoInterface = value
		};
	}

	public new IRecallConditionByEntityType_SetValue ToSetValue()
	{
		return new IRecallConditionByEntityType_SetValue
		{
			Type = Type,
			Operation = Operation,
			EntityTypes = EntityTypes,
			AreaIds = AreaIds
		};
	}
}
