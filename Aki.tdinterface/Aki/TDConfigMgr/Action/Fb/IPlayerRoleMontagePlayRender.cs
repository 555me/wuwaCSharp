using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayerRoleMontagePlayRender : IRenderPlayerRoleMontageControl
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayerRoleMontagePlayRender Instance;

	private IMontageId? _MontageIdCache;

	private bool _MontageIdInited;

	public override ERenderPlayerRoleMontageControlType Type => (ERenderPlayerRoleMontageControlType)Instance.Type;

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

	public virtual IMontageId MontageId
	{
		get
		{
			if (_MontageIdInited)
			{
				return _MontageIdCache;
			}
			_MontageIdInited = true;
			_MontageIdCache = IMontageId.Create(Instance.MontageId);
			return _MontageIdCache;
		}
	}

	public virtual int? FaceExpressionId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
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
			if ((Instance.NullMask & 4) == 0)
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
			if ((Instance.NullMask & 8) == 0)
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
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.CanBeInterruptedByInput;
		}
	}

	public static IPlayerRoleMontagePlayRender Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayerRoleMontagePlayRender? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayerRoleMontagePlayRender
		{
			Instance = instance.Value
		};
	}
}
