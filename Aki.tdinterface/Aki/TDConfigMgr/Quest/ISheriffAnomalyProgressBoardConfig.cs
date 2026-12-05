using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISheriffAnomalyProgressBoardConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.ISheriffAnomalyProgressBoardConfig? FbInstance;

	protected ISheriffAnomalyProgressBoardConfig_SetValue? PocoInterface;

	public virtual int AnomalyId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AnomalyId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AnomalyId;
		}
		set
		{
			GetOrCreatePoco().AnomalyId = value;
		}
	}

	private ISheriffAnomalyProgressBoardConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISheriffAnomalyProgressBoardConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISheriffAnomalyProgressBoardConfig_SetValue());
	}

	public static ISheriffAnomalyProgressBoardConfig Create(Aki.TDConfigMgr.Quest.Fb.ISheriffAnomalyProgressBoardConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISheriffAnomalyProgressBoardConfig
		{
			FbInstance = instance
		};
	}

	public static ISheriffAnomalyProgressBoardConfig CreateFromSetValue(ISheriffAnomalyProgressBoardConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISheriffAnomalyProgressBoardConfig
		{
			PocoInterface = value
		};
	}

	public ISheriffAnomalyProgressBoardConfig_SetValue ToSetValue()
	{
		return new ISheriffAnomalyProgressBoardConfig_SetValue
		{
			AnomalyId = AnomalyId
		};
	}
}
