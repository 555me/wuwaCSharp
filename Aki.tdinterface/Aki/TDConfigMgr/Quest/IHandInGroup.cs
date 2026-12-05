using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IHandInGroup : IHandInItem
{
	protected new Aki.TDConfigMgr.Quest.Fb.IHandInGroup? FbInstance;

	protected new IHandInGroup_SetValue? PocoInterface;

	private IHandInItemRange _ChoiceRangeCache;

	private bool _ChoiceRangeInited;

	public override EHandInItemType HandInType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HandInType;
			}
			if (PocoInterface == null)
			{
				return EHandInItemType.ItemIds;
			}
			return PocoInterface.HandInType;
		}
		set
		{
			GetOrCreatePoco().HandInType = value;
		}
	}

	public override List<int> ItemIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ItemIds;
			}
			return PocoInterface?.ItemIds;
		}
		set
		{
			GetOrCreatePoco().ItemIds = value;
		}
	}

	public override int Count
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Count;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Count;
		}
		set
		{
			GetOrCreatePoco().Count = value;
		}
	}

	public virtual int Slot
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Slot;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Slot;
		}
		set
		{
			GetOrCreatePoco().Slot = value;
		}
	}

	public virtual IHandInItemRange? ChoiceRange
	{
		get
		{
			if (_ChoiceRangeInited)
			{
				return _ChoiceRangeCache;
			}
			_ChoiceRangeInited = true;
			if (FbInstance != null)
			{
				_ChoiceRangeCache = IHandInItemRange.Create(FbInstance.ChoiceRange);
			}
			else
			{
				_ChoiceRangeCache = PocoInterface?.ChoiceRange;
			}
			return _ChoiceRangeCache;
		}
		set
		{
			GetOrCreatePoco().ChoiceRange = value;
			_ChoiceRangeInited = false;
		}
	}

	private IHandInGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHandInGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHandInGroup_SetValue());
	}

	public static IHandInGroup Create(Aki.TDConfigMgr.Quest.Fb.IHandInGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHandInGroup
		{
			FbInstance = instance
		};
	}

	public static IHandInGroup CreateFromSetValue(IHandInGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHandInGroup
		{
			PocoInterface = value
		};
	}

	public new IHandInGroup_SetValue ToSetValue()
	{
		return new IHandInGroup_SetValue
		{
			HandInType = HandInType,
			ItemIds = ItemIds,
			Count = Count,
			Slot = Slot,
			ChoiceRange = ChoiceRange
		};
	}
}
