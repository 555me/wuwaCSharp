using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class DollGrabMachineComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.DollGrabMachineComponent? FbInstance;

	protected new DollGrabMachineComponent_SetValue? PocoInterface;

	private List<IDollGrabItem> _ItemsCache;

	private bool _ItemsInited;

	private IDollGrabInfiniteModeData _InfiniteModeDataCache;

	private bool _InfiniteModeDataInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual EDollGrabShowcaseBelongType BelongType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BelongType;
			}
			if (PocoInterface == null)
			{
				return EDollGrabShowcaseBelongType.LandOfXuanfang;
			}
			return PocoInterface.BelongType;
		}
		set
		{
			GetOrCreatePoco().BelongType = value;
		}
	}

	public virtual float TimeLimit
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimeLimit;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TimeLimit;
		}
		set
		{
			GetOrCreatePoco().TimeLimit = value;
		}
	}

	public virtual float? PlayCost
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayCost;
			}
			return PocoInterface?.PlayCost;
		}
		set
		{
			GetOrCreatePoco().PlayCost = value;
		}
	}

	public virtual List<IDollGrabItem> Items
	{
		get
		{
			if (_ItemsInited)
			{
				return _ItemsCache;
			}
			_ItemsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IDollGrabItem> items = FbInstance.Items;
				if (items != null)
				{
					_ItemsCache = new List<IDollGrabItem>(items.Count);
					for (int i = 0; i < items.Count; i++)
					{
						_ItemsCache.Add(IDollGrabItem.Create(items[i]));
					}
				}
			}
			else
			{
				_ItemsCache = PocoInterface?.Items;
			}
			return _ItemsCache;
		}
		set
		{
			GetOrCreatePoco().Items = value;
			_ItemsInited = false;
		}
	}

	public virtual IDollGrabInfiniteModeData? InfiniteModeData
	{
		get
		{
			if (_InfiniteModeDataInited)
			{
				return _InfiniteModeDataCache;
			}
			_InfiniteModeDataInited = true;
			if (FbInstance != null)
			{
				_InfiniteModeDataCache = IDollGrabInfiniteModeData.Create(FbInstance.InfiniteModeData);
			}
			else
			{
				_InfiniteModeDataCache = PocoInterface?.InfiniteModeData;
			}
			return _InfiniteModeDataCache;
		}
		set
		{
			GetOrCreatePoco().InfiniteModeData = value;
			_InfiniteModeDataInited = false;
		}
	}

	public virtual string? AkEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AkEvent;
			}
			return PocoInterface?.AkEvent;
		}
		set
		{
			GetOrCreatePoco().AkEvent = value;
		}
	}

	private DollGrabMachineComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DollGrabMachineComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DollGrabMachineComponent_SetValue());
	}

	public static DollGrabMachineComponent Create(Aki.TDConfigMgr.Component.Fb.DollGrabMachineComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DollGrabMachineComponent
		{
			FbInstance = instance
		};
	}

	public static DollGrabMachineComponent CreateFromSetValue(DollGrabMachineComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DollGrabMachineComponent
		{
			PocoInterface = value
		};
	}

	public new DollGrabMachineComponent_SetValue ToSetValue()
	{
		return new DollGrabMachineComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			BelongType = BelongType,
			TimeLimit = TimeLimit,
			PlayCost = PlayCost,
			Items = Items,
			InfiniteModeData = InfiniteModeData,
			AkEvent = AkEvent
		};
	}
}
