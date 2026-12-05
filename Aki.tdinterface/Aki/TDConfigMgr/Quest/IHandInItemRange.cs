using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IHandInItemRange
{
	protected Aki.TDConfigMgr.Quest.Fb.IHandInItemRange? FbInstance;

	protected IHandInItemRange_SetValue? PocoInterface;

	public virtual EHandInItemType HandInType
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

	public virtual List<int> ItemIds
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

	private IHandInItemRange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHandInItemRange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHandInItemRange_SetValue());
	}

	public static IHandInItemRange Create(Aki.TDConfigMgr.Quest.Fb.IHandInItemRange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHandInItemRange
		{
			FbInstance = instance
		};
	}

	public static IHandInItemRange CreateFromSetValue(IHandInItemRange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHandInItemRange
		{
			PocoInterface = value
		};
	}

	public IHandInItemRange_SetValue ToSetValue()
	{
		return new IHandInItemRange_SetValue
		{
			HandInType = HandInType,
			ItemIds = ItemIds
		};
	}
}
