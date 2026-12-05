using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AddFlowInteractOption : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AddFlowInteractOption? FbInstance;

	protected AddFlowInteractOption_SetValue? PocoInterface;

	private IInteractOption _OptionCache;

	private bool _OptionInited;

	public virtual IInteractOption Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			if (FbInstance != null)
			{
				_OptionCache = IInteractOption.Create(FbInstance.Option);
			}
			else
			{
				_OptionCache = PocoInterface?.Option;
			}
			return _OptionCache;
		}
		set
		{
			GetOrCreatePoco().Option = value;
			_OptionInited = false;
		}
	}

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual bool? DelayRemoveByQuestEnd
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayRemoveByQuestEnd;
			}
			return PocoInterface?.DelayRemoveByQuestEnd;
		}
		set
		{
			GetOrCreatePoco().DelayRemoveByQuestEnd = value;
		}
	}

	public virtual string? InteractToken
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InteractToken;
			}
			return PocoInterface?.InteractToken;
		}
		set
		{
			GetOrCreatePoco().InteractToken = value;
		}
	}

	private AddFlowInteractOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AddFlowInteractOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AddFlowInteractOption_SetValue());
	}

	public static AddFlowInteractOption Create(Aki.TDConfigMgr.Action.Fb.AddFlowInteractOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AddFlowInteractOption
		{
			FbInstance = instance
		};
	}

	public static AddFlowInteractOption CreateFromSetValue(AddFlowInteractOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AddFlowInteractOption
		{
			PocoInterface = value
		};
	}

	public AddFlowInteractOption_SetValue ToSetValue()
	{
		return new AddFlowInteractOption_SetValue
		{
			Option = Option,
			EntityId = EntityId,
			DelayRemoveByQuestEnd = DelayRemoveByQuestEnd,
			InteractToken = InteractToken
		};
	}
}
