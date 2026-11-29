using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRecallConditionByGroup : IRecallConditionBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRecallConditionByGroup? FbInstance;

	protected new IRecallConditionByGroup_SetValue? PocoInterface;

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

	public virtual List<int> GroupIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GroupIds;
			}
			return PocoInterface?.GroupIds;
		}
		set
		{
			GetOrCreatePoco().GroupIds = value;
		}
	}

	private IRecallConditionByGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRecallConditionByGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRecallConditionByGroup_SetValue());
	}

	public static IRecallConditionByGroup Create(Aki.TDConfigMgr.Quest.Fb.IRecallConditionByGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRecallConditionByGroup
		{
			FbInstance = instance
		};
	}

	public static IRecallConditionByGroup CreateFromSetValue(IRecallConditionByGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRecallConditionByGroup
		{
			PocoInterface = value
		};
	}

	public new IRecallConditionByGroup_SetValue ToSetValue()
	{
		return new IRecallConditionByGroup_SetValue
		{
			Type = Type,
			Operation = Operation,
			GroupIds = GroupIds
		};
	}
}
