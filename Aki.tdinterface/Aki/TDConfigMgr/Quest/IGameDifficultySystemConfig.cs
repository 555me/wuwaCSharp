using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IGameDifficultySystemConfig : IEnableSystemConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.IGameDifficultySystemConfig? FbInstance;

	protected new IGameDifficultySystemConfig_SetValue? PocoInterface;

	public override EEnableSystemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnableSystemType.GradingSystem;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IGameDifficultySystemConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGameDifficultySystemConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGameDifficultySystemConfig_SetValue());
	}

	public static IGameDifficultySystemConfig Create(Aki.TDConfigMgr.Quest.Fb.IGameDifficultySystemConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGameDifficultySystemConfig
		{
			FbInstance = instance
		};
	}

	public static IGameDifficultySystemConfig CreateFromSetValue(IGameDifficultySystemConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGameDifficultySystemConfig
		{
			PocoInterface = value
		};
	}

	public new IGameDifficultySystemConfig_SetValue ToSetValue()
	{
		return new IGameDifficultySystemConfig_SetValue
		{
			Type = Type
		};
	}
}
