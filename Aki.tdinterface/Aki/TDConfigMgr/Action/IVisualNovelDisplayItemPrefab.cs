using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelDisplayItemPrefab : IVisualNovelDisplayItemBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelDisplayItemPrefab? FbInstance;

	protected new IVisualNovelDisplayItemPrefab_SetValue? PocoInterface;

	public override EVisualNovelDisplayItemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelDisplayItemType.Image;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int PrefabId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PrefabId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PrefabId;
		}
		set
		{
			GetOrCreatePoco().PrefabId = value;
		}
	}

	private IVisualNovelDisplayItemPrefab_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelDisplayItemPrefab 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelDisplayItemPrefab_SetValue());
	}

	public static IVisualNovelDisplayItemPrefab Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelDisplayItemPrefab? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelDisplayItemPrefab
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelDisplayItemPrefab CreateFromSetValue(IVisualNovelDisplayItemPrefab_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelDisplayItemPrefab
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelDisplayItemPrefab_SetValue ToSetValue()
	{
		return new IVisualNovelDisplayItemPrefab_SetValue
		{
			Type = Type,
			PrefabId = PrefabId
		};
	}
}
