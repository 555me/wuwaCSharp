using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayerRoleMontagePlay : IPlayerRoleMontageControl
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayerRoleMontagePlay Instance;

	public override EPlayerRoleMontageControlType Type => (EPlayerRoleMontageControlType)Instance.Type;

	public virtual EMainCharacterSkin? MainCharacterSkin
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EMainCharacterSkin)Instance.MainCharacterSkin;
		}
	}

	public virtual string? RoleAbp => Instance.RoleAbp;

	public virtual int MontageId => Instance.MontageId;

	public virtual bool? IsAbpMontage
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsAbpMontage;
		}
	}

	public virtual int? FaceExpressionId
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.FaceExpressionId;
		}
	}

	public virtual float? LoopDuration
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.LoopDuration;
		}
	}

	public virtual int? RepeatTimes
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.RepeatTimes;
		}
	}

	public virtual bool? CanBeInterruptedByInput
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.CanBeInterruptedByInput;
		}
	}

	public static IPlayerRoleMontagePlay Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayerRoleMontagePlay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayerRoleMontagePlay
		{
			Instance = instance.Value
		};
	}
}
