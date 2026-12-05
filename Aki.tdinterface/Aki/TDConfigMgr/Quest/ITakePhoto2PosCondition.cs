using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2PosCondition
{
	protected Aki.TDConfigMgr.Quest.Fb.ITakePhoto2PosCondition? FbInstance;

	protected ITakePhoto2PosCondition_SetValue? PocoInterface;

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

	private ITakePhoto2PosCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITakePhoto2PosCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2PosCondition_SetValue());
	}

	public static ITakePhoto2PosCondition Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2PosCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2PosCondition
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2PosCondition CreateFromSetValue(ITakePhoto2PosCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2PosCondition
		{
			PocoInterface = value
		};
	}

	public ITakePhoto2PosCondition_SetValue ToSetValue()
	{
		return new ITakePhoto2PosCondition_SetValue
		{
			RangeEntity = RangeEntity
		};
	}
}
