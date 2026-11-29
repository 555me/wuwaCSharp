using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IFreezeOnSightGamePlayConfig : ISpecialGamePlayConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.IFreezeOnSightGamePlayConfig? FbInstance;

	protected new IFreezeOnSightGamePlayConfig_SetValue? PocoInterface;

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

	private IFreezeOnSightGamePlayConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFreezeOnSightGamePlayConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFreezeOnSightGamePlayConfig_SetValue());
	}

	public static IFreezeOnSightGamePlayConfig Create(Aki.TDConfigMgr.Quest.Fb.IFreezeOnSightGamePlayConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFreezeOnSightGamePlayConfig
		{
			FbInstance = instance
		};
	}

	public static IFreezeOnSightGamePlayConfig CreateFromSetValue(IFreezeOnSightGamePlayConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFreezeOnSightGamePlayConfig
		{
			PocoInterface = value
		};
	}

	public new IFreezeOnSightGamePlayConfig_SetValue ToSetValue()
	{
		return new IFreezeOnSightGamePlayConfig_SetValue
		{
			Type = Type
		};
	}
}
