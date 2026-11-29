using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class DollGrabMachineComponent : IComponentBase
{
	private IDollGrabMachineComponent Instance;

	private List<IDollGrabItem> _ItemsCache;

	private bool _ItemsInited;

	private IDollGrabInfiniteModeData? _InfiniteModeDataCache;

	private bool _InfiniteModeDataInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual EDollGrabShowcaseBelongType BelongType => (EDollGrabShowcaseBelongType)Instance.BelongType;

	public virtual float TimeLimit => Instance.TimeLimit;

	public virtual float? PlayCost
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.PlayCost;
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
			int itemsLength = Instance.ItemsLength;
			_ItemsCache = new List<IDollGrabItem>(itemsLength);
			for (int i = 0; i < itemsLength; i++)
			{
				_ItemsCache.Add(IDollGrabItem.Create(Instance.Items(i)));
			}
			return _ItemsCache;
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
			_InfiniteModeDataCache = IDollGrabInfiniteModeData.Create(Instance.InfiniteModeData);
			return _InfiniteModeDataCache;
		}
	}

	public virtual string? AkEvent => Instance.AkEvent;

	public static DollGrabMachineComponent Create(IDollGrabMachineComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DollGrabMachineComponent
		{
			Instance = instance.Value
		};
	}
}
