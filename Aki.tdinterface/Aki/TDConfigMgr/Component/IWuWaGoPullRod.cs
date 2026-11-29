using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoPullRod : IWuWaGoEntityBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IWuWaGoPullRod? FbInstance;

	protected new IWuWaGoPullRod_SetValue? PocoInterface;

	private List<IWuWaGoInteractStateAction> _InteractConfigCache;

	private bool _InteractConfigInited;

	public override EWuWaGoEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWuWaGoEntityType.LevelCenter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IWuWaGoInteractStateAction> InteractConfig
	{
		get
		{
			if (_InteractConfigInited)
			{
				return _InteractConfigCache;
			}
			_InteractConfigInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IWuWaGoInteractStateAction> interactConfig = FbInstance.InteractConfig;
				if (interactConfig != null)
				{
					_InteractConfigCache = new List<IWuWaGoInteractStateAction>(interactConfig.Count);
					for (int i = 0; i < interactConfig.Count; i++)
					{
						_InteractConfigCache.Add(IWuWaGoInteractStateAction.Create(interactConfig[i]));
					}
				}
			}
			else
			{
				_InteractConfigCache = PocoInterface?.InteractConfig;
			}
			return _InteractConfigCache;
		}
		set
		{
			GetOrCreatePoco().InteractConfig = value;
			_InteractConfigInited = false;
		}
	}

	private IWuWaGoPullRod_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWuWaGoPullRod 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWuWaGoPullRod_SetValue());
	}

	public static IWuWaGoPullRod Create(Aki.TDConfigMgr.Component.Fb.IWuWaGoPullRod? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWuWaGoPullRod
		{
			FbInstance = instance
		};
	}

	public static IWuWaGoPullRod CreateFromSetValue(IWuWaGoPullRod_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWuWaGoPullRod
		{
			PocoInterface = value
		};
	}

	public new IWuWaGoPullRod_SetValue ToSetValue()
	{
		return new IWuWaGoPullRod_SetValue
		{
			Type = Type,
			InteractConfig = InteractConfig
		};
	}
}
