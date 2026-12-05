using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionPreOption : ITalkOptionPreConditionBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkOptionPreOption? FbInstance;

	protected new ITalkOptionPreOption_SetValue? PocoInterface;

	public override ETalkOptionPreConditionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETalkOptionPreConditionType.PreOption;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> PreOptions
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PreOptions;
			}
			return PocoInterface?.PreOptions;
		}
		set
		{
			GetOrCreatePoco().PreOptions = value;
		}
	}

	private ITalkOptionPreOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkOptionPreOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOptionPreOption_SetValue());
	}

	public static ITalkOptionPreOption Create(Aki.TDConfigMgr.Action.Fb.ITalkOptionPreOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOptionPreOption
		{
			FbInstance = instance
		};
	}

	public static ITalkOptionPreOption CreateFromSetValue(ITalkOptionPreOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOptionPreOption
		{
			PocoInterface = value
		};
	}

	public new ITalkOptionPreOption_SetValue ToSetValue()
	{
		return new ITalkOptionPreOption_SetValue
		{
			Type = Type,
			PreOptions = PreOptions
		};
	}
}
