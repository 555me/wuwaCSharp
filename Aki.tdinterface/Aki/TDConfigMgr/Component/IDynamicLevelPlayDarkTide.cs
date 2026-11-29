using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDynamicLevelPlayDarkTide : IDynamicLevelPlayTypeBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IDynamicLevelPlayDarkTide? FbInstance;

	protected new IDynamicLevelPlayDarkTide_SetValue? PocoInterface;

	public override EDynamicLevelPlayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDynamicLevelPlayType.DarkTide;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> SpotTags
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpotTags;
			}
			return PocoInterface?.SpotTags;
		}
		set
		{
			GetOrCreatePoco().SpotTags = value;
		}
	}

	private IDynamicLevelPlayDarkTide_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDynamicLevelPlayDarkTide 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDynamicLevelPlayDarkTide_SetValue());
	}

	public static IDynamicLevelPlayDarkTide Create(Aki.TDConfigMgr.Component.Fb.IDynamicLevelPlayDarkTide? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDynamicLevelPlayDarkTide
		{
			FbInstance = instance
		};
	}

	public static IDynamicLevelPlayDarkTide CreateFromSetValue(IDynamicLevelPlayDarkTide_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDynamicLevelPlayDarkTide
		{
			PocoInterface = value
		};
	}

	public new IDynamicLevelPlayDarkTide_SetValue ToSetValue()
	{
		return new IDynamicLevelPlayDarkTide_SetValue
		{
			Type = Type,
			SpotTags = SpotTags
		};
	}
}
