using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFixedAngleTurntable : ITurntableControlType
{
	protected new Aki.TDConfigMgr.Component.Fb.IFixedAngleTurntable? FbInstance;

	protected new IFixedAngleTurntable_SetValue? PocoInterface;

	private List<IFixedAngleItem> _ItemConfigCache;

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

	public virtual List<IFixedAngleItem> ItemConfig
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
				List<Aki.TDConfigMgr.Component.Fb.IFixedAngleItem> itemConfig = FbInstance.ItemConfig;
				if (itemConfig != null)
				{
					_ItemConfigCache = new List<IFixedAngleItem>(itemConfig.Count);
					for (int i = 0; i < itemConfig.Count; i++)
					{
						_ItemConfigCache.Add(IFixedAngleItem.Create(itemConfig[i]));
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

	private IFixedAngleTurntable_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFixedAngleTurntable 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFixedAngleTurntable_SetValue());
	}

	public static IFixedAngleTurntable Create(Aki.TDConfigMgr.Component.Fb.IFixedAngleTurntable? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFixedAngleTurntable
		{
			FbInstance = instance
		};
	}

	public static IFixedAngleTurntable CreateFromSetValue(IFixedAngleTurntable_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFixedAngleTurntable
		{
			PocoInterface = value
		};
	}

	public new IFixedAngleTurntable_SetValue ToSetValue()
	{
		return new IFixedAngleTurntable_SetValue
		{
			Type = Type,
			RotationSpeed = RotationSpeed,
			ItemConfig = ItemConfig
		};
	}
}
