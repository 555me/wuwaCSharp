using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IStalkingGamePlayConfig : ISpecialGamePlayConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.IStalkingGamePlayConfig? FbInstance;

	protected new IStalkingGamePlayConfig_SetValue? PocoInterface;

	public override ESpecialGamePlayConfigType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpecialGamePlayConfigType.Stalking;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IStalkingGamePlayConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStalkingGamePlayConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStalkingGamePlayConfig_SetValue());
	}

	public static IStalkingGamePlayConfig Create(Aki.TDConfigMgr.Quest.Fb.IStalkingGamePlayConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStalkingGamePlayConfig
		{
			FbInstance = instance
		};
	}

	public static IStalkingGamePlayConfig CreateFromSetValue(IStalkingGamePlayConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStalkingGamePlayConfig
		{
			PocoInterface = value
		};
	}

	public new IStalkingGamePlayConfig_SetValue ToSetValue()
	{
		return new IStalkingGamePlayConfig_SetValue
		{
			Type = Type
		};
	}
}
