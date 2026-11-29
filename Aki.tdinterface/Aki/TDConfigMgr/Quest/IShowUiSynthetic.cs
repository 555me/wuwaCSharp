using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IShowUiSynthetic : IShowUiCrafting
{
	protected new Aki.TDConfigMgr.Quest.Fb.IShowUiSynthetic? FbInstance;

	protected new IShowUiSynthetic_SetValue? PocoInterface;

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

	private IShowUiSynthetic_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IShowUiSynthetic 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IShowUiSynthetic_SetValue());
	}

	public static IShowUiSynthetic Create(Aki.TDConfigMgr.Quest.Fb.IShowUiSynthetic? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowUiSynthetic
		{
			FbInstance = instance
		};
	}

	public static IShowUiSynthetic CreateFromSetValue(IShowUiSynthetic_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowUiSynthetic
		{
			PocoInterface = value
		};
	}

	public new IShowUiSynthetic_SetValue ToSetValue()
	{
		return new IShowUiSynthetic_SetValue
		{
			Type = Type,
			EntityIds = EntityIds,
			ProductIds = ProductIds
		};
	}
}
