using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISheriffReasoningBoardConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.ISheriffReasoningBoardConfig? FbInstance;

	protected ISheriffReasoningBoardConfig_SetValue? PocoInterface;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private ISheriffReasoningBoardConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISheriffReasoningBoardConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISheriffReasoningBoardConfig_SetValue());
	}

	public static ISheriffReasoningBoardConfig Create(Aki.TDConfigMgr.Quest.Fb.ISheriffReasoningBoardConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISheriffReasoningBoardConfig
		{
			FbInstance = instance
		};
	}

	public static ISheriffReasoningBoardConfig CreateFromSetValue(ISheriffReasoningBoardConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISheriffReasoningBoardConfig
		{
			PocoInterface = value
		};
	}

	public ISheriffReasoningBoardConfig_SetValue ToSetValue()
	{
		return new ISheriffReasoningBoardConfig_SetValue
		{
			Id = Id
		};
	}
}
