using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeleportTransitionInDigitalScreen : ITeleportTransitionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITeleportTransitionInDigitalScreen? FbInstance;

	protected new ITeleportTransitionInDigitalScreen_SetValue? PocoInterface;

	public override ETeleportTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int ConfigId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ConfigId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ConfigId;
		}
		set
		{
			GetOrCreatePoco().ConfigId = value;
		}
	}

	private ITeleportTransitionInDigitalScreen_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleportTransitionInDigitalScreen 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleportTransitionInDigitalScreen_SetValue());
	}

	public static ITeleportTransitionInDigitalScreen Create(Aki.TDConfigMgr.Action.Fb.ITeleportTransitionInDigitalScreen? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleportTransitionInDigitalScreen
		{
			FbInstance = instance
		};
	}

	public static ITeleportTransitionInDigitalScreen CreateFromSetValue(ITeleportTransitionInDigitalScreen_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleportTransitionInDigitalScreen
		{
			PocoInterface = value
		};
	}

	public new ITeleportTransitionInDigitalScreen_SetValue ToSetValue()
	{
		return new ITeleportTransitionInDigitalScreen_SetValue
		{
			Type = Type,
			ConfigId = ConfigId
		};
	}
}
