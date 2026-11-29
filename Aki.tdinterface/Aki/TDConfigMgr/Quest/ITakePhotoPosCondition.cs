using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhotoPosCondition
{
	protected Aki.TDConfigMgr.Quest.Fb.ITakePhotoPosCondition? FbInstance;

	protected ITakePhotoPosCondition_SetValue? PocoInterface;

	public virtual int RangeEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RangeEntity;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RangeEntity;
		}
		set
		{
			GetOrCreatePoco().RangeEntity = value;
		}
	}

	public virtual string TidDescription
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidDescription;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidDescription;
		}
		set
		{
			GetOrCreatePoco().TidDescription = value;
		}
	}

	public virtual string? EdTidDescription
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidDescription;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidDescription = value;
		}
	}

	private ITakePhotoPosCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITakePhotoPosCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhotoPosCondition_SetValue());
	}

	public static ITakePhotoPosCondition Create(Aki.TDConfigMgr.Quest.Fb.ITakePhotoPosCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhotoPosCondition
		{
			FbInstance = instance
		};
	}

	public static ITakePhotoPosCondition CreateFromSetValue(ITakePhotoPosCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhotoPosCondition
		{
			PocoInterface = value
		};
	}

	public ITakePhotoPosCondition_SetValue ToSetValue()
	{
		return new ITakePhotoPosCondition_SetValue
		{
			RangeEntity = RangeEntity,
			TidDescription = TidDescription,
			EdTidDescription = EdTidDescription
		};
	}
}
