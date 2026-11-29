using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILookAtTarget : IDefaultLookAtType
{
	protected new Aki.TDConfigMgr.Action.Fb.ILookAtTarget? FbInstance;

	protected new ILookAtTarget_SetValue? PocoInterface;

	private List<INpcLookAtConfig> _LookAtConfigsCache;

	private bool _LookAtConfigsInited;

	public override EDefaultLookAtType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDefaultLookAtType.LookAtBubbleEntity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<INpcLookAtConfig> LookAtConfigs
	{
		get
		{
			if (_LookAtConfigsInited)
			{
				return _LookAtConfigsCache;
			}
			_LookAtConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.INpcLookAtConfig> lookAtConfigs = FbInstance.LookAtConfigs;
				if (lookAtConfigs != null)
				{
					_LookAtConfigsCache = new List<INpcLookAtConfig>(lookAtConfigs.Count);
					for (int i = 0; i < lookAtConfigs.Count; i++)
					{
						_LookAtConfigsCache.Add(INpcLookAtConfig.Create(lookAtConfigs[i]));
					}
				}
			}
			else
			{
				_LookAtConfigsCache = PocoInterface?.LookAtConfigs;
			}
			return _LookAtConfigsCache;
		}
		set
		{
			GetOrCreatePoco().LookAtConfigs = value;
			_LookAtConfigsInited = false;
		}
	}

	private ILookAtTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILookAtTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILookAtTarget_SetValue());
	}

	public static ILookAtTarget Create(Aki.TDConfigMgr.Action.Fb.ILookAtTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILookAtTarget
		{
			FbInstance = instance
		};
	}

	public static ILookAtTarget CreateFromSetValue(ILookAtTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILookAtTarget
		{
			PocoInterface = value
		};
	}

	public new ILookAtTarget_SetValue ToSetValue()
	{
		return new ILookAtTarget_SetValue
		{
			Type = Type,
			LookAtConfigs = LookAtConfigs
		};
	}
}
