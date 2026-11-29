using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IShowUiCrafting : IShowUi
{
	protected new Aki.TDConfigMgr.Quest.Fb.IShowUiCrafting? FbInstance;

	protected new IShowUiCrafting_SetValue? PocoInterface;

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

	public virtual List<int>? EntityIds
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

	public virtual List<int>? ProductIds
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

	private IShowUiCrafting_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IShowUiCrafting 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IShowUiCrafting_SetValue());
	}

	public static IShowUiCrafting Create(Aki.TDConfigMgr.Quest.Fb.IShowUiCrafting? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowUiCrafting
		{
			FbInstance = instance
		};
	}

	public static IShowUiCrafting CreateFromSetValue(IShowUiCrafting_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowUiCrafting
		{
			PocoInterface = value
		};
	}

	public new IShowUiCrafting_SetValue ToSetValue()
	{
		return new IShowUiCrafting_SetValue
		{
			Type = Type,
			EntityIds = EntityIds,
			ProductIds = ProductIds
		};
	}
}
