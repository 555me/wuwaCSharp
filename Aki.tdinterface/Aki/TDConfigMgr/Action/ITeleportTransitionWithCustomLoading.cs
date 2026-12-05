using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeleportTransitionWithCustomLoading : ITeleportTransitionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithCustomLoading? FbInstance;

	protected new ITeleportTransitionWithCustomLoading_SetValue? PocoInterface;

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

	private ITeleportTransitionWithCustomLoading_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleportTransitionWithCustomLoading 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleportTransitionWithCustomLoading_SetValue());
	}

	public static ITeleportTransitionWithCustomLoading Create(Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithCustomLoading? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleportTransitionWithCustomLoading
		{
			FbInstance = instance
		};
	}

	public static ITeleportTransitionWithCustomLoading CreateFromSetValue(ITeleportTransitionWithCustomLoading_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleportTransitionWithCustomLoading
		{
			PocoInterface = value
		};
	}

	public new ITeleportTransitionWithCustomLoading_SetValue ToSetValue()
	{
		return new ITeleportTransitionWithCustomLoading_SetValue
		{
			Type = Type,
			ConfigId = ConfigId
		};
	}
}
