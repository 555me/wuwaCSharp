using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICheckFlowLookAt : IOverrideLookAtType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICheckFlowLookAt? FbInstance;

	protected new ICheckFlowLookAt_SetValue? PocoInterface;

	private List<ICheckFlowLookAtConfig> _CheckFlowLookAtConfigsCache;

	private bool _CheckFlowLookAtConfigsInited;

	public override EOverrideLookAtType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EOverrideLookAtType.CheckFlowLookAt;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ICheckFlowLookAtConfig> CheckFlowLookAtConfigs
	{
		get
		{
			if (_CheckFlowLookAtConfigsInited)
			{
				return _CheckFlowLookAtConfigsCache;
			}
			_CheckFlowLookAtConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ICheckFlowLookAtConfig> checkFlowLookAtConfigs = FbInstance.CheckFlowLookAtConfigs;
				if (checkFlowLookAtConfigs != null)
				{
					_CheckFlowLookAtConfigsCache = new List<ICheckFlowLookAtConfig>(checkFlowLookAtConfigs.Count);
					for (int i = 0; i < checkFlowLookAtConfigs.Count; i++)
					{
						_CheckFlowLookAtConfigsCache.Add(ICheckFlowLookAtConfig.Create(checkFlowLookAtConfigs[i]));
					}
				}
			}
			else
			{
				_CheckFlowLookAtConfigsCache = PocoInterface?.CheckFlowLookAtConfigs;
			}
			return _CheckFlowLookAtConfigsCache;
		}
		set
		{
			GetOrCreatePoco().CheckFlowLookAtConfigs = value;
			_CheckFlowLookAtConfigsInited = false;
		}
	}

	private ICheckFlowLookAt_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICheckFlowLookAt 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICheckFlowLookAt_SetValue());
	}

	public static ICheckFlowLookAt Create(Aki.TDConfigMgr.Action.Fb.ICheckFlowLookAt? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICheckFlowLookAt
		{
			FbInstance = instance
		};
	}

	public static ICheckFlowLookAt CreateFromSetValue(ICheckFlowLookAt_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICheckFlowLookAt
		{
			PocoInterface = value
		};
	}

	public new ICheckFlowLookAt_SetValue ToSetValue()
	{
		return new ICheckFlowLookAt_SetValue
		{
			Type = Type,
			CheckFlowLookAtConfigs = CheckFlowLookAtConfigs
		};
	}
}
