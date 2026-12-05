using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRecallConditionByTemplate : IRecallConditionBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRecallConditionByTemplate? FbInstance;

	protected new IRecallConditionByTemplate_SetValue? PocoInterface;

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

	public virtual List<string> Templates
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Templates;
			}
			return PocoInterface?.Templates;
		}
		set
		{
			GetOrCreatePoco().Templates = value;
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

	private IRecallConditionByTemplate_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRecallConditionByTemplate 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRecallConditionByTemplate_SetValue());
	}

	public static IRecallConditionByTemplate Create(Aki.TDConfigMgr.Quest.Fb.IRecallConditionByTemplate? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRecallConditionByTemplate
		{
			FbInstance = instance
		};
	}

	public static IRecallConditionByTemplate CreateFromSetValue(IRecallConditionByTemplate_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRecallConditionByTemplate
		{
			PocoInterface = value
		};
	}

	public new IRecallConditionByTemplate_SetValue ToSetValue()
	{
		return new IRecallConditionByTemplate_SetValue
		{
			Type = Type,
			Operation = Operation,
			Templates = Templates,
			AreaIds = AreaIds
		};
	}
}
