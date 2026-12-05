using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMontageDataRender
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMontageDataRender Instance;

	private IMontageParam? _BaseMontageCache;

	private bool _BaseMontageInited;

	private IMontageParam? _OverlayMontageCache;

	private bool _OverlayMontageInited;

	private List<IActorFxEmotePlay>? _FxEmoteCache;

	private bool _FxEmoteInited;

	public virtual int ActorIndex => Instance.ActorIndex;

	public virtual IMontageParam? BaseMontage
	{
		get
		{
			if (_BaseMontageInited)
			{
				return _BaseMontageCache;
			}
			_BaseMontageInited = true;
			_BaseMontageCache = IMontageParam.Create(Instance.BaseMontage);
			return _BaseMontageCache;
		}
	}

	public virtual bool? EndLoopingMontage
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.EndLoopingMontage;
		}
	}

	public virtual bool? EndMontageDirectly
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.EndMontageDirectly;
		}
	}

	public virtual bool? StartFromLoop
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.StartFromLoop;
		}
	}

	public virtual IMontageParam? OverlayMontage
	{
		get
		{
			if (_OverlayMontageInited)
			{
				return _OverlayMontageCache;
			}
			_OverlayMontageInited = true;
			_OverlayMontageCache = IMontageParam.Create(Instance.OverlayMontage);
			return _OverlayMontageCache;
		}
	}

	public virtual int? FaceExpressionId
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.FaceExpressionId;
		}
	}

	public virtual bool? KeepFaceExpression
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.KeepFaceExpression;
		}
	}

	public virtual float? DelayTime
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.DelayTime;
		}
	}

	public virtual List<IActorFxEmotePlay>? FxEmote
	{
		get
		{
			if (_FxEmoteInited)
			{
				return _FxEmoteCache;
			}
			_FxEmoteInited = true;
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			int fxEmoteLength = Instance.FxEmoteLength;
			_FxEmoteCache = new List<IActorFxEmotePlay>(fxEmoteLength);
			for (int i = 0; i < fxEmoteLength; i++)
			{
				_FxEmoteCache.Add(IActorFxEmotePlay.Create(Instance.FxEmote(i)));
			}
			return _FxEmoteCache;
		}
	}

	public static IMontageDataRender Create(Aki.UniverseEditor.Interface.Fbs.Action.IMontageDataRender? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMontageDataRender
		{
			Instance = instance.Value
		};
	}
}
