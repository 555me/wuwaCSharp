using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICameraTransition : ILevelSequenceTransitionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICameraTransition? FbInstance;

	protected new ICameraTransition_SetValue? PocoInterface;

	public override ELevelSequenceTransition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELevelSequenceTransition.Camera;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override float? Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			return PocoInterface?.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	private ICameraTransition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICameraTransition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICameraTransition_SetValue());
	}

	public static ICameraTransition Create(Aki.TDConfigMgr.Action.Fb.ICameraTransition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICameraTransition
		{
			FbInstance = instance
		};
	}

	public static ICameraTransition CreateFromSetValue(ICameraTransition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICameraTransition
		{
			PocoInterface = value
		};
	}

	public new ICameraTransition_SetValue ToSetValue()
	{
		return new ICameraTransition_SetValue
		{
			Type = Type,
			Duration = Duration
		};
	}
}
