using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IItemObtain : IShowUi
{
	protected new Aki.TDConfigMgr.Quest.Fb.IItemObtain? FbInstance;

	protected new IItemObtain_SetValue? PocoInterface;

	public override EShowUiType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EShowUiType.All;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int>? ItemIds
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

	private IItemObtain_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IItemObtain 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IItemObtain_SetValue());
	}

	public static IItemObtain Create(Aki.TDConfigMgr.Quest.Fb.IItemObtain? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IItemObtain
		{
			FbInstance = instance
		};
	}

	public static IItemObtain CreateFromSetValue(IItemObtain_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IItemObtain
		{
			PocoInterface = value
		};
	}

	public new IItemObtain_SetValue ToSetValue()
	{
		return new IItemObtain_SetValue
		{
			Type = Type,
			ItemIds = ItemIds
		};
	}
}
