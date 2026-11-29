using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IShowUiForging : IShowUiCrafting
{
	protected new Aki.TDConfigMgr.Quest.Fb.IShowUiForging? FbInstance;

	protected new IShowUiForging_SetValue? PocoInterface;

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

	public override List<int>? EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	public override List<int>? ProductIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ProductIds;
			}
			return PocoInterface?.ProductIds;
		}
		set
		{
			GetOrCreatePoco().ProductIds = value;
		}
	}

	private IShowUiForging_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IShowUiForging 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IShowUiForging_SetValue());
	}

	public static IShowUiForging Create(Aki.TDConfigMgr.Quest.Fb.IShowUiForging? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowUiForging
		{
			FbInstance = instance
		};
	}

	public static IShowUiForging CreateFromSetValue(IShowUiForging_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowUiForging
		{
			PocoInterface = value
		};
	}

	public new IShowUiForging_SetValue ToSetValue()
	{
		return new IShowUiForging_SetValue
		{
			Type = Type,
			EntityIds = EntityIds,
			ProductIds = ProductIds
		};
	}
}
