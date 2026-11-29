using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMaskTransition : ILevelSequenceTransitionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMaskTransition? FbInstance;

	protected new IMaskTransition_SetValue? PocoInterface;

	private IEaseData _FadeInCache;

	private bool _FadeInInited;

	private IEaseData _FadeOutCache;

	private bool _FadeOutInited;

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

	public virtual ETransitionMask Mask
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Mask;
			}
			if (PocoInterface == null)
			{
				return ETransitionMask.BlackMask;
			}
			return PocoInterface.Mask;
		}
		set
		{
			GetOrCreatePoco().Mask = value;
		}
	}

	public virtual IEaseData? FadeIn
	{
		get
		{
			if (_FadeInInited)
			{
				return _FadeInCache;
			}
			_FadeInInited = true;
			if (FbInstance != null)
			{
				_FadeInCache = IEaseData.Create(FbInstance.FadeIn);
			}
			else
			{
				_FadeInCache = PocoInterface?.FadeIn;
			}
			return _FadeInCache;
		}
		set
		{
			GetOrCreatePoco().FadeIn = value;
			_FadeInInited = false;
		}
	}

	public virtual IEaseData? FadeOut
	{
		get
		{
			if (_FadeOutInited)
			{
				return _FadeOutCache;
			}
			_FadeOutInited = true;
			if (FbInstance != null)
			{
				_FadeOutCache = IEaseData.Create(FbInstance.FadeOut);
			}
			else
			{
				_FadeOutCache = PocoInterface?.FadeOut;
			}
			return _FadeOutCache;
		}
		set
		{
			GetOrCreatePoco().FadeOut = value;
			_FadeOutInited = false;
		}
	}

	private IMaskTransition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMaskTransition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMaskTransition_SetValue());
	}

	public static IMaskTransition Create(Aki.TDConfigMgr.Action.Fb.IMaskTransition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMaskTransition
		{
			FbInstance = instance
		};
	}

	public static IMaskTransition CreateFromSetValue(IMaskTransition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMaskTransition
		{
			PocoInterface = value
		};
	}

	public new IMaskTransition_SetValue ToSetValue()
	{
		return new IMaskTransition_SetValue
		{
			Type = Type,
			Duration = Duration,
			Mask = Mask,
			FadeIn = FadeIn,
			FadeOut = FadeOut
		};
	}
}
