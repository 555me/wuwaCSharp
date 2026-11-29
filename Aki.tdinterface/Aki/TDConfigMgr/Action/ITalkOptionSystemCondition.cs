using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionSystemCondition : ITalkOptionPreConditionBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkOptionSystemCondition? FbInstance;

	protected new ITalkOptionSystemCondition_SetValue? PocoInterface;

	private ITalkOptionConditionSolarSchool _SystemCache;

	private bool _SystemInited;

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

	public virtual ITalkOptionConditionSolarSchool System
	{
		get
		{
			if (_SystemInited)
			{
				return _SystemCache;
			}
			_SystemInited = true;
			if (FbInstance != null)
			{
				_SystemCache = ITalkOptionConditionSolarSchool.Create(FbInstance.System);
			}
			else
			{
				_SystemCache = PocoInterface?.System;
			}
			return _SystemCache;
		}
		set
		{
			GetOrCreatePoco().System = value;
			_SystemInited = false;
		}
	}

	public virtual bool? HideWhenUnmet
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HideWhenUnmet;
			}
			return PocoInterface?.HideWhenUnmet;
		}
		set
		{
			GetOrCreatePoco().HideWhenUnmet = value;
		}
	}

	public virtual bool? HideConditionTextWhenUnmet
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HideConditionTextWhenUnmet;
			}
			return PocoInterface?.HideConditionTextWhenUnmet;
		}
		set
		{
			GetOrCreatePoco().HideConditionTextWhenUnmet = value;
		}
	}

	public virtual string? TidReplaceTextWhenUnmet
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidReplaceTextWhenUnmet;
			}
			return PocoInterface?.TidReplaceTextWhenUnmet;
		}
		set
		{
			GetOrCreatePoco().TidReplaceTextWhenUnmet = value;
		}
	}

	private ITalkOptionSystemCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkOptionSystemCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOptionSystemCondition_SetValue());
	}

	public static ITalkOptionSystemCondition Create(Aki.TDConfigMgr.Action.Fb.ITalkOptionSystemCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOptionSystemCondition
		{
			FbInstance = instance
		};
	}

	public static ITalkOptionSystemCondition CreateFromSetValue(ITalkOptionSystemCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOptionSystemCondition
		{
			PocoInterface = value
		};
	}

	public new ITalkOptionSystemCondition_SetValue ToSetValue()
	{
		return new ITalkOptionSystemCondition_SetValue
		{
			Type = Type,
			System = System,
			HideWhenUnmet = HideWhenUnmet,
			HideConditionTextWhenUnmet = HideConditionTextWhenUnmet,
			TidReplaceTextWhenUnmet = TidReplaceTextWhenUnmet
		};
	}
}
