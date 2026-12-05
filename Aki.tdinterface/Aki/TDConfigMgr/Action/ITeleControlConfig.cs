using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeleControlConfig : IExploreConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ITeleControlConfig? FbInstance;

	protected new ITeleControlConfig_SetValue? PocoInterface;

	public override EExploreStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExploreStateType.TeleControl;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ETeleControlType TeleControlType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TeleControlType;
			}
			if (PocoInterface == null)
			{
				return ETeleControlType.BigWorld;
			}
			return PocoInterface.TeleControlType;
		}
		set
		{
			GetOrCreatePoco().TeleControlType = value;
		}
	}

	private ITeleControlConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleControlConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleControlConfig_SetValue());
	}

	public static ITeleControlConfig Create(Aki.TDConfigMgr.Action.Fb.ITeleControlConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleControlConfig
		{
			FbInstance = instance
		};
	}

	public static ITeleControlConfig CreateFromSetValue(ITeleControlConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleControlConfig
		{
			PocoInterface = value
		};
	}

	public new ITeleControlConfig_SetValue ToSetValue()
	{
		return new ITeleControlConfig_SetValue
		{
			Type = Type,
			TeleControlType = TeleControlType
		};
	}
}
