using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkItemDisableAutoSelectOptionGroup
{
	protected Aki.TDConfigMgr.Action.Fb.ITalkItemDisableAutoSelectOptionGroup? FbInstance;

	protected ITalkItemDisableAutoSelectOptionGroup_SetValue? PocoInterface;

	public virtual string? TextKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TextKey;
			}
			return PocoInterface?.TextKey;
		}
		set
		{
			GetOrCreatePoco().TextKey = value;
		}
	}

	public virtual int? IconId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IconId;
			}
			return PocoInterface?.IconId;
		}
		set
		{
			GetOrCreatePoco().IconId = value;
		}
	}

	private ITalkItemDisableAutoSelectOptionGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkItemDisableAutoSelectOptionGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkItemDisableAutoSelectOptionGroup_SetValue());
	}

	public static ITalkItemDisableAutoSelectOptionGroup Create(Aki.TDConfigMgr.Action.Fb.ITalkItemDisableAutoSelectOptionGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkItemDisableAutoSelectOptionGroup
		{
			FbInstance = instance
		};
	}

	public static ITalkItemDisableAutoSelectOptionGroup CreateFromSetValue(ITalkItemDisableAutoSelectOptionGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkItemDisableAutoSelectOptionGroup
		{
			PocoInterface = value
		};
	}

	public ITalkItemDisableAutoSelectOptionGroup_SetValue ToSetValue()
	{
		return new ITalkItemDisableAutoSelectOptionGroup_SetValue
		{
			TextKey = TextKey,
			IconId = IconId
		};
	}
}
