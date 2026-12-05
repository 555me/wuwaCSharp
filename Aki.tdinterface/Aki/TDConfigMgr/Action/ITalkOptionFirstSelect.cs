using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionFirstSelect : ITalkOptionPreConditionBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkOptionFirstSelect? FbInstance;

	protected new ITalkOptionFirstSelect_SetValue? PocoInterface;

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

	private ITalkOptionFirstSelect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkOptionFirstSelect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOptionFirstSelect_SetValue());
	}

	public static ITalkOptionFirstSelect Create(Aki.TDConfigMgr.Action.Fb.ITalkOptionFirstSelect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOptionFirstSelect
		{
			FbInstance = instance
		};
	}

	public static ITalkOptionFirstSelect CreateFromSetValue(ITalkOptionFirstSelect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOptionFirstSelect
		{
			PocoInterface = value
		};
	}

	public new ITalkOptionFirstSelect_SetValue ToSetValue()
	{
		return new ITalkOptionFirstSelect_SetValue
		{
			Type = Type
		};
	}
}
