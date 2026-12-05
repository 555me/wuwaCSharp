using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IShowUiCook : IShowUiCrafting
{
	protected new Aki.TDConfigMgr.Quest.Fb.IShowUiCook? FbInstance;

	protected new IShowUiCook_SetValue? PocoInterface;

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

	private IShowUiCook_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IShowUiCook 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IShowUiCook_SetValue());
	}

	public static IShowUiCook Create(Aki.TDConfigMgr.Quest.Fb.IShowUiCook? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowUiCook
		{
			FbInstance = instance
		};
	}

	public static IShowUiCook CreateFromSetValue(IShowUiCook_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowUiCook
		{
			PocoInterface = value
		};
	}

	public new IShowUiCook_SetValue ToSetValue()
	{
		return new IShowUiCook_SetValue
		{
			Type = Type,
			EntityIds = EntityIds,
			ProductIds = ProductIds
		};
	}
}
