using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInteractEntityPartPrefabBind : IInteractEntityPartBindBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IInteractEntityPartPrefabBind? FbInstance;

	protected new IInteractEntityPartPrefabBind_SetValue? PocoInterface;

	private List<IInteractEntityPartPrefabOptionPoint> _OptionPointsCache;

	private bool _OptionPointsInited;

	public override EInteractEntityPartBindType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractEntityPartBindType.Prefab;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IInteractEntityPartPrefabOptionPoint> OptionPoints
	{
		get
		{
			if (_OptionPointsInited)
			{
				return _OptionPointsCache;
			}
			_OptionPointsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IInteractEntityPartPrefabOptionPoint> optionPoints = FbInstance.OptionPoints;
				if (optionPoints != null)
				{
					_OptionPointsCache = new List<IInteractEntityPartPrefabOptionPoint>(optionPoints.Count);
					for (int i = 0; i < optionPoints.Count; i++)
					{
						_OptionPointsCache.Add(IInteractEntityPartPrefabOptionPoint.Create(optionPoints[i]));
					}
				}
			}
			else
			{
				_OptionPointsCache = PocoInterface?.OptionPoints;
			}
			return _OptionPointsCache;
		}
		set
		{
			GetOrCreatePoco().OptionPoints = value;
			_OptionPointsInited = false;
		}
	}

	private IInteractEntityPartPrefabBind_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractEntityPartPrefabBind 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractEntityPartPrefabBind_SetValue());
	}

	public static IInteractEntityPartPrefabBind Create(Aki.TDConfigMgr.Component.Fb.IInteractEntityPartPrefabBind? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractEntityPartPrefabBind
		{
			FbInstance = instance
		};
	}

	public static IInteractEntityPartPrefabBind CreateFromSetValue(IInteractEntityPartPrefabBind_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractEntityPartPrefabBind
		{
			PocoInterface = value
		};
	}

	public new IInteractEntityPartPrefabBind_SetValue ToSetValue()
	{
		return new IInteractEntityPartPrefabBind_SetValue
		{
			Type = Type,
			OptionPoints = OptionPoints
		};
	}
}
