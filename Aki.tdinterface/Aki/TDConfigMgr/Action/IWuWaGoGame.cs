using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IWuWaGoGame : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IWuWaGoGame? FbInstance;

	protected new IWuWaGoGame_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int LevelCenterId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LevelCenterId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LevelCenterId;
		}
		set
		{
			GetOrCreatePoco().LevelCenterId = value;
		}
	}

	private IWuWaGoGame_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWuWaGoGame 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWuWaGoGame_SetValue());
	}

	public static IWuWaGoGame Create(Aki.TDConfigMgr.Action.Fb.IWuWaGoGame? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWuWaGoGame
		{
			FbInstance = instance
		};
	}

	public static IWuWaGoGame CreateFromSetValue(IWuWaGoGame_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWuWaGoGame
		{
			PocoInterface = value
		};
	}

	public new IWuWaGoGame_SetValue ToSetValue()
	{
		return new IWuWaGoGame_SetValue
		{
			Type = Type,
			LevelCenterId = LevelCenterId
		};
	}
}
