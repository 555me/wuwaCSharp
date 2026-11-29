using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class INewHandInItemsProjectionMachine : INewHandInItemsBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.INewHandInItemsProjectionMachine? FbInstance;

	protected new INewHandInItemsProjectionMachine_SetValue? PocoInterface;

	public override ENewHandInItemsType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENewHandInItemsType.ProjectionMachine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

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

	private INewHandInItemsProjectionMachine_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INewHandInItemsProjectionMachine 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INewHandInItemsProjectionMachine_SetValue());
	}

	public static INewHandInItemsProjectionMachine Create(Aki.TDConfigMgr.Quest.Fb.INewHandInItemsProjectionMachine? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INewHandInItemsProjectionMachine
		{
			FbInstance = instance
		};
	}

	public static INewHandInItemsProjectionMachine CreateFromSetValue(INewHandInItemsProjectionMachine_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INewHandInItemsProjectionMachine
		{
			PocoInterface = value
		};
	}

	public new INewHandInItemsProjectionMachine_SetValue ToSetValue()
	{
		return new INewHandInItemsProjectionMachine_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			ItemId = ItemId
		};
	}
}
