using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ClientExecEntityPrefabAction : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ClientExecEntityPrefabAction? FbInstance;

	protected ClientExecEntityPrefabAction_SetValue? PocoInterface;

	private IClientModifyEntityPrefabParams _OptionCache;

	private bool _OptionInited;

	public virtual IClientModifyEntityPrefabParams Option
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
				_OptionCache = IClientModifyEntityPrefabParams.Create(FbInstance.Option);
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

	private ClientExecEntityPrefabAction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ClientExecEntityPrefabAction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ClientExecEntityPrefabAction_SetValue());
	}

	public static ClientExecEntityPrefabAction Create(Aki.TDConfigMgr.Action.Fb.ClientExecEntityPrefabAction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ClientExecEntityPrefabAction
		{
			FbInstance = instance
		};
	}

	public static ClientExecEntityPrefabAction CreateFromSetValue(ClientExecEntityPrefabAction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ClientExecEntityPrefabAction
		{
			PocoInterface = value
		};
	}

	public ClientExecEntityPrefabAction_SetValue ToSetValue()
	{
		return new ClientExecEntityPrefabAction_SetValue
		{
			Option = Option
		};
	}
}
