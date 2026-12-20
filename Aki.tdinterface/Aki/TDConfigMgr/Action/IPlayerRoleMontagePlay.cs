using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayerRoleMontagePlay : IPlayerRoleMontageControl
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayerRoleMontagePlay? FbInstance;

	protected new IPlayerRoleMontagePlay_SetValue? PocoInterface;

	public override EPlayerRoleMontageControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPlayerRoleMontageControlType.Play;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual EMainCharacterSkin? MainCharacterSkin
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MainCharacterSkin;
			}
			return PocoInterface?.MainCharacterSkin;
		}
		set
		{
			GetOrCreatePoco().MainCharacterSkin = value;
		}
	}

	public virtual string? RoleAbp
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RoleAbp;
			}
			return PocoInterface?.RoleAbp;
		}
		set
		{
			GetOrCreatePoco().RoleAbp = value;
		}
	}

	public virtual int MontageId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MontageId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MontageId;
		}
		set
		{
			GetOrCreatePoco().MontageId = value;
		}
	}

	public virtual bool? IsAbpMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAbpMontage;
			}
			return PocoInterface?.IsAbpMontage;
		}
		set
		{
			GetOrCreatePoco().IsAbpMontage = value;
		}
	}

	public virtual int? FaceExpressionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FaceExpressionId;
			}
			return PocoInterface?.FaceExpressionId;
		}
		set
		{
			GetOrCreatePoco().FaceExpressionId = value;
		}
	}

	public virtual float? LoopDuration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LoopDuration;
			}
			return PocoInterface?.LoopDuration;
		}
		set
		{
			GetOrCreatePoco().LoopDuration = value;
		}
	}

	public virtual int? RepeatTimes
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RepeatTimes;
			}
			return PocoInterface?.RepeatTimes;
		}
		set
		{
			GetOrCreatePoco().RepeatTimes = value;
		}
	}

	public virtual bool? CanBeInterruptedByInput
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CanBeInterruptedByInput;
			}
			return PocoInterface?.CanBeInterruptedByInput;
		}
		set
		{
			GetOrCreatePoco().CanBeInterruptedByInput = value;
		}
	}

	private IPlayerRoleMontagePlay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPlayerRoleMontagePlay_SetValue());
	}

	public static IPlayerRoleMontagePlay Create(Aki.TDConfigMgr.Action.Fb.IPlayerRoleMontagePlay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayerRoleMontagePlay
		{
			FbInstance = instance
		};
	}

	public static IPlayerRoleMontagePlay CreateFromSetValue(IPlayerRoleMontagePlay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayerRoleMontagePlay
		{
			PocoInterface = value
		};
	}

	public new IPlayerRoleMontagePlay_SetValue ToSetValue()
	{
		return new IPlayerRoleMontagePlay_SetValue
		{
			Type = Type,
			MainCharacterSkin = MainCharacterSkin,
			RoleAbp = RoleAbp,
			MontageId = MontageId,
			IsAbpMontage = IsAbpMontage,
			FaceExpressionId = FaceExpressionId,
			LoopDuration = LoopDuration,
			RepeatTimes = RepeatTimes,
			CanBeInterruptedByInput = CanBeInterruptedByInput
		};
	}
}
