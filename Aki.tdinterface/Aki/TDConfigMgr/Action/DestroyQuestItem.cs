using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DestroyQuestItem : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DestroyQuestItem? FbInstance;

	protected DestroyQuestItem_SetValue? PocoInterface;

	public virtual int ItemId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ItemId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ItemId;
		}
		set
		{
			GetOrCreatePoco().ItemId = value;
		}
	}

	public virtual int Count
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

	public virtual bool IsAll
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAll;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsAll;
		}
		set
		{
			GetOrCreatePoco().IsAll = value;
		}
	}

	private DestroyQuestItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DestroyQuestItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DestroyQuestItem_SetValue());
	}

	public static DestroyQuestItem Create(Aki.TDConfigMgr.Action.Fb.DestroyQuestItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DestroyQuestItem
		{
			FbInstance = instance
		};
	}

	public static DestroyQuestItem CreateFromSetValue(DestroyQuestItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DestroyQuestItem
		{
			PocoInterface = value
		};
	}

	public DestroyQuestItem_SetValue ToSetValue()
	{
		return new DestroyQuestItem_SetValue
		{
			ItemId = ItemId,
			Count = Count,
			IsAll = IsAll
		};
	}
}
