using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInteractEntityPartModelBind : IInteractEntityPartBindBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IInteractEntityPartModelBind? FbInstance;

	protected new IInteractEntityPartModelBind_SetValue? PocoInterface;

	private List<IInteractEntityPartModelOptionPoint> _OptionPointsCache;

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

	public virtual List<IInteractEntityPartModelOptionPoint> OptionPoints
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
				List<Aki.TDConfigMgr.Component.Fb.IInteractEntityPartModelOptionPoint> optionPoints = FbInstance.OptionPoints;
				if (optionPoints != null)
				{
					_OptionPointsCache = new List<IInteractEntityPartModelOptionPoint>(optionPoints.Count);
					for (int i = 0; i < optionPoints.Count; i++)
					{
						_OptionPointsCache.Add(IInteractEntityPartModelOptionPoint.Create(optionPoints[i]));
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

	private IInteractEntityPartModelBind_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractEntityPartModelBind 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractEntityPartModelBind_SetValue());
	}

	public static IInteractEntityPartModelBind Create(Aki.TDConfigMgr.Component.Fb.IInteractEntityPartModelBind? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractEntityPartModelBind
		{
			FbInstance = instance
		};
	}

	public static IInteractEntityPartModelBind CreateFromSetValue(IInteractEntityPartModelBind_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractEntityPartModelBind
		{
			PocoInterface = value
		};
	}

	public new IInteractEntityPartModelBind_SetValue ToSetValue()
	{
		return new IInteractEntityPartModelBind_SetValue
		{
			Type = Type,
			OptionPoints = OptionPoints
		};
	}
}
