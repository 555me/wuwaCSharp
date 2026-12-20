using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayerRoleMontagePlayRender : IRenderPlayerRoleMontageControl
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayerRoleMontagePlayRender? FbInstance;

	protected new IPlayerRoleMontagePlayRender_SetValue? PocoInterface;

	private IMontageId _MontageIdCache;

	private bool _MontageIdInited;

	public override ERenderPlayerRoleMontageControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERenderPlayerRoleMontageControlType.Play;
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

	public virtual IMontageId MontageId
	{
		get
		{
			if (_MontageIdInited)
			{
				return _MontageIdCache;
			}
			_MontageIdInited = true;
			if (FbInstance != null)
			{
				_MontageIdCache = IMontageId.Create(FbInstance.MontageId);
			}
			else
			{
				_MontageIdCache = PocoInterface?.MontageId;
			}
			return _MontageIdCache;
		}
		set
		{
			GetOrCreatePoco().MontageId = value;
			_MontageIdInited = false;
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

	private IPlayerRoleMontagePlayRender_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPlayerRoleMontagePlayRender_SetValue());
	}

	public static IPlayerRoleMontagePlayRender Create(Aki.TDConfigMgr.Action.Fb.IPlayerRoleMontagePlayRender? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayerRoleMontagePlayRender
		{
			FbInstance = instance
		};
	}

	public static IPlayerRoleMontagePlayRender CreateFromSetValue(IPlayerRoleMontagePlayRender_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayerRoleMontagePlayRender
		{
			PocoInterface = value
		};
	}

	public new IPlayerRoleMontagePlayRender_SetValue ToSetValue()
	{
		return new IPlayerRoleMontagePlayRender_SetValue
		{
			Type = Type,
			MainCharacterSkin = MainCharacterSkin,
			RoleAbp = RoleAbp,
			MontageId = MontageId,
			FaceExpressionId = FaceExpressionId,
			LoopDuration = LoopDuration,
			RepeatTimes = RepeatTimes,
			CanBeInterruptedByInput = CanBeInterruptedByInput
		};
	}
}
