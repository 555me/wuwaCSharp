using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ILevelPlayRecallConfig : IRecallConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.ILevelPlayRecallConfig? FbInstance;

	protected new ILevelPlayRecallConfig_SetValue? PocoInterface;

	public override int RecallId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RecallId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RecallId;
		}
		set
		{
			GetOrCreatePoco().RecallId = value;
		}
	}

	public virtual List<int> RecallEntityList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RecallEntityList;
			}
			return PocoInterface?.RecallEntityList;
		}
		set
		{
			GetOrCreatePoco().RecallEntityList = value;
		}
	}

	private ILevelPlayRecallConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILevelPlayRecallConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILevelPlayRecallConfig_SetValue());
	}

	public static ILevelPlayRecallConfig Create(Aki.TDConfigMgr.Quest.Fb.ILevelPlayRecallConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILevelPlayRecallConfig
		{
			FbInstance = instance
		};
	}

	public static ILevelPlayRecallConfig CreateFromSetValue(ILevelPlayRecallConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILevelPlayRecallConfig
		{
			PocoInterface = value
		};
	}

	public new ILevelPlayRecallConfig_SetValue ToSetValue()
	{
		return new ILevelPlayRecallConfig_SetValue
		{
			RecallId = RecallId,
			RecallEntityList = RecallEntityList
		};
	}
}
