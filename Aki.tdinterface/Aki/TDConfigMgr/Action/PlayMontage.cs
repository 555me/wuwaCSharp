using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PlayMontage : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PlayMontage? FbInstance;

	protected PlayMontage_SetValue? PocoInterface;

	private IActionMontage _ActionMontageCache;

	private bool _ActionMontageInited;

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual IActionMontage ActionMontage
	{
		get
		{
			if (_ActionMontageInited)
			{
				return _ActionMontageCache;
			}
			_ActionMontageInited = true;
			if (FbInstance != null)
			{
				_ActionMontageCache = IActionMontage.Create(FbInstance.ActionMontage);
			}
			else
			{
				_ActionMontageCache = PocoInterface?.ActionMontage;
			}
			return _ActionMontageCache;
		}
		set
		{
			GetOrCreatePoco().ActionMontage = value;
			_ActionMontageInited = false;
		}
	}

	public virtual string? ExpressionMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExpressionMontage;
			}
			return PocoInterface?.ExpressionMontage;
		}
		set
		{
			GetOrCreatePoco().ExpressionMontage = value;
		}
	}

	public virtual string? MouthSequence
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MouthSequence;
			}
			return PocoInterface?.MouthSequence;
		}
		set
		{
			GetOrCreatePoco().MouthSequence = value;
		}
	}

	public virtual int? Duration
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

	private PlayMontage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PlayMontage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PlayMontage_SetValue());
	}

	public static PlayMontage Create(Aki.TDConfigMgr.Action.Fb.PlayMontage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PlayMontage
		{
			FbInstance = instance
		};
	}

	public static PlayMontage CreateFromSetValue(PlayMontage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PlayMontage
		{
			PocoInterface = value
		};
	}

	public PlayMontage_SetValue ToSetValue()
	{
		return new PlayMontage_SetValue
		{
			EntityId = EntityId,
			ActionMontage = ActionMontage,
			ExpressionMontage = ExpressionMontage,
			MouthSequence = MouthSequence,
			Duration = Duration
		};
	}
}
