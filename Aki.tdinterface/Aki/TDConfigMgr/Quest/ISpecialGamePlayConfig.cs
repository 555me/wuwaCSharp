using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISpecialGamePlayConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.ISpecialGamePlayConfig? FbInstance;

	protected ISpecialGamePlayConfig_SetValue? PocoInterface;

	public virtual ESpecialGamePlayConfigType Type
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

	private ISpecialGamePlayConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpecialGamePlayConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpecialGamePlayConfig_SetValue());
	}

	public static ISpecialGamePlayConfig Create(Aki.TDConfigMgr.Quest.Fb.ISpecialGamePlayConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpecialGamePlayConfig
		{
			FbInstance = instance
		};
	}

	public static ISpecialGamePlayConfig CreateFromSetValue(ISpecialGamePlayConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpecialGamePlayConfig
		{
			PocoInterface = value
		};
	}

	public ISpecialGamePlayConfig_SetValue ToSetValue()
	{
		return new ISpecialGamePlayConfig_SetValue
		{
			Type = Type
		};
	}
}
