using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IAddInteractOption
{
	protected Aki.TDConfigMgr.Quest.Fb.IAddInteractOption? FbInstance;

	protected IAddInteractOption_SetValue? PocoInterface;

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

	public virtual bool? IsManualFinish
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsManualFinish;
			}
			return PocoInterface?.IsManualFinish;
		}
		set
		{
			GetOrCreatePoco().IsManualFinish = value;
		}
	}

	public virtual bool? IsManualDelete
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsManualDelete;
			}
			return PocoInterface?.IsManualDelete;
		}
		set
		{
			GetOrCreatePoco().IsManualDelete = value;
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

	private IAddInteractOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAddInteractOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAddInteractOption_SetValue());
	}

	public static IAddInteractOption Create(Aki.TDConfigMgr.Quest.Fb.IAddInteractOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAddInteractOption
		{
			FbInstance = instance
		};
	}

	public static IAddInteractOption CreateFromSetValue(IAddInteractOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAddInteractOption
		{
			PocoInterface = value
		};
	}

	public IAddInteractOption_SetValue ToSetValue()
	{
		return new IAddInteractOption_SetValue
		{
			Option = Option,
			EntityId = EntityId,
			IsManualFinish = IsManualFinish,
			IsManualDelete = IsManualDelete,
			InteractToken = InteractToken
		};
	}
}
