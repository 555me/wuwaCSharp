using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFreeAngleTurntable : ITurntableControlType
{
	protected new Aki.TDConfigMgr.Component.Fb.IFreeAngleTurntable? FbInstance;

	protected new IFreeAngleTurntable_SetValue? PocoInterface;

	private List<IFreeAngleItem> _ItemConfigCache;

	private bool _ItemConfigInited;

	public override EControllerType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EControllerType.FreeAngle;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override int RotationSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RotationSpeed;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RotationSpeed;
		}
		set
		{
			GetOrCreatePoco().RotationSpeed = value;
		}
	}

	public virtual List<IFreeAngleItem> ItemConfig
	{
		get
		{
			if (_ItemConfigInited)
			{
				return _ItemConfigCache;
			}
			_ItemConfigInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IFreeAngleItem> itemConfig = FbInstance.ItemConfig;
				if (itemConfig != null)
				{
					_ItemConfigCache = new List<IFreeAngleItem>(itemConfig.Count);
					for (int i = 0; i < itemConfig.Count; i++)
					{
						_ItemConfigCache.Add(IFreeAngleItem.Create(itemConfig[i]));
					}
				}
			}
			else
			{
				_ItemConfigCache = PocoInterface?.ItemConfig;
			}
			return _ItemConfigCache;
		}
		set
		{
			GetOrCreatePoco().ItemConfig = value;
			_ItemConfigInited = false;
		}
	}

	public virtual int IntervalAngle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IntervalAngle;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.IntervalAngle;
		}
		set
		{
			GetOrCreatePoco().IntervalAngle = value;
		}
	}

	private IFreeAngleTurntable_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFreeAngleTurntable 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFreeAngleTurntable_SetValue());
	}

	public static IFreeAngleTurntable Create(Aki.TDConfigMgr.Component.Fb.IFreeAngleTurntable? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFreeAngleTurntable
		{
			FbInstance = instance
		};
	}

	public static IFreeAngleTurntable CreateFromSetValue(IFreeAngleTurntable_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFreeAngleTurntable
		{
			PocoInterface = value
		};
	}

	public new IFreeAngleTurntable_SetValue ToSetValue()
	{
		return new IFreeAngleTurntable_SetValue
		{
			Type = Type,
			RotationSpeed = RotationSpeed,
			ItemConfig = ItemConfig,
			IntervalAngle = IntervalAngle
		};
	}
}
