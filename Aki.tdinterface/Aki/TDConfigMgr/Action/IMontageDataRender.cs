using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMontageDataRender
{
	protected Aki.TDConfigMgr.Action.Fb.IMontageDataRender? FbInstance;

	protected IMontageDataRender_SetValue? PocoInterface;

	private IMontageParam _BaseMontageCache;

	private bool _BaseMontageInited;

	private IMontageParam _OverlayMontageCache;

	private bool _OverlayMontageInited;

	private List<IActorFxEmotePlay>? _FxEmoteCache;

	private bool _FxEmoteInited;

	public virtual int ActorIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActorIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ActorIndex;
		}
		set
		{
			GetOrCreatePoco().ActorIndex = value;
		}
	}

	public virtual IMontageParam? BaseMontage
	{
		get
		{
			if (_BaseMontageInited)
			{
				return _BaseMontageCache;
			}
			_BaseMontageInited = true;
			if (FbInstance != null)
			{
				_BaseMontageCache = IMontageParam.Create(FbInstance.BaseMontage);
			}
			else
			{
				_BaseMontageCache = PocoInterface?.BaseMontage;
			}
			return _BaseMontageCache;
		}
		set
		{
			GetOrCreatePoco().BaseMontage = value;
			_BaseMontageInited = false;
		}
	}

	public virtual bool? EndLoopingMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EndLoopingMontage;
			}
			return PocoInterface?.EndLoopingMontage;
		}
		set
		{
			GetOrCreatePoco().EndLoopingMontage = value;
		}
	}

	public virtual bool? EndMontageDirectly
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EndMontageDirectly;
			}
			return PocoInterface?.EndMontageDirectly;
		}
		set
		{
			GetOrCreatePoco().EndMontageDirectly = value;
		}
	}

	public virtual bool? StartFromLoop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StartFromLoop;
			}
			return PocoInterface?.StartFromLoop;
		}
		set
		{
			GetOrCreatePoco().StartFromLoop = value;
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
			if (FbInstance != null)
			{
				_OverlayMontageCache = IMontageParam.Create(FbInstance.OverlayMontage);
			}
			else
			{
				_OverlayMontageCache = PocoInterface?.OverlayMontage;
			}
			return _OverlayMontageCache;
		}
		set
		{
			GetOrCreatePoco().OverlayMontage = value;
			_OverlayMontageInited = false;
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

	public virtual bool? KeepFaceExpression
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepFaceExpression;
			}
			return PocoInterface?.KeepFaceExpression;
		}
		set
		{
			GetOrCreatePoco().KeepFaceExpression = value;
		}
	}

	public virtual float? DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			return PocoInterface?.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IActorFxEmotePlay> fxEmote = FbInstance.FxEmote;
				if (fxEmote != null)
				{
					_FxEmoteCache = new List<IActorFxEmotePlay>(fxEmote.Count);
					for (int i = 0; i < fxEmote.Count; i++)
					{
						_FxEmoteCache.Add(IActorFxEmotePlay.Create(fxEmote[i]));
					}
				}
			}
			else
			{
				_FxEmoteCache = PocoInterface?.FxEmote;
			}
			return _FxEmoteCache;
		}
		set
		{
			GetOrCreatePoco().FxEmote = value;
			_FxEmoteInited = false;
		}
	}

	private IMontageDataRender_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMontageDataRender 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMontageDataRender_SetValue());
	}

	public static IMontageDataRender Create(Aki.TDConfigMgr.Action.Fb.IMontageDataRender? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMontageDataRender
		{
			FbInstance = instance
		};
	}

	public static IMontageDataRender CreateFromSetValue(IMontageDataRender_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMontageDataRender
		{
			PocoInterface = value
		};
	}

	public IMontageDataRender_SetValue ToSetValue()
	{
		return new IMontageDataRender_SetValue
		{
			ActorIndex = ActorIndex,
			BaseMontage = BaseMontage,
			EndLoopingMontage = EndLoopingMontage,
			EndMontageDirectly = EndMontageDirectly,
			StartFromLoop = StartFromLoop,
			OverlayMontage = OverlayMontage,
			FaceExpressionId = FaceExpressionId,
			KeepFaceExpression = KeepFaceExpression,
			DelayTime = DelayTime,
			FxEmote = FxEmote
		};
	}
}
