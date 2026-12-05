using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISequenceInteractStage
{
	protected Aki.TDConfigMgr.Action.Fb.ISequenceInteractStage? FbInstance;

	protected ISequenceInteractStage_SetValue? PocoInterface;

	private List<IInteractPoint> _InteractPointsCache;

	private bool _InteractPointsInited;

	public virtual List<IInteractEffect>? EnterStageEffects
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnterStageEffects;
			}
			return PocoInterface?.EnterStageEffects;
		}
		set
		{
			GetOrCreatePoco().EnterStageEffects = value;
		}
	}

	public virtual List<IInteractPoint> InteractPoints
	{
		get
		{
			if (_InteractPointsInited)
			{
				return _InteractPointsCache;
			}
			_InteractPointsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IInteractPoint> interactPoints = FbInstance.InteractPoints;
				if (interactPoints != null)
				{
					_InteractPointsCache = new List<IInteractPoint>(interactPoints.Count);
					for (int i = 0; i < interactPoints.Count; i++)
					{
						_InteractPointsCache.Add(IInteractPoint.Create(interactPoints[i]));
					}
				}
			}
			else
			{
				_InteractPointsCache = PocoInterface?.InteractPoints;
			}
			return _InteractPointsCache;
		}
		set
		{
			GetOrCreatePoco().InteractPoints = value;
			_InteractPointsInited = false;
		}
	}

	public virtual string? UiTipText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UiTipText;
			}
			return PocoInterface?.UiTipText;
		}
		set
		{
			GetOrCreatePoco().UiTipText = value;
		}
	}

	public virtual bool? IsResetAfterStageEnd
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsResetAfterStageEnd;
			}
			return PocoInterface?.IsResetAfterStageEnd;
		}
		set
		{
			GetOrCreatePoco().IsResetAfterStageEnd = value;
		}
	}

	private ISequenceInteractStage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISequenceInteractStage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISequenceInteractStage_SetValue());
	}

	public static ISequenceInteractStage Create(Aki.TDConfigMgr.Action.Fb.ISequenceInteractStage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISequenceInteractStage
		{
			FbInstance = instance
		};
	}

	public static ISequenceInteractStage CreateFromSetValue(ISequenceInteractStage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISequenceInteractStage
		{
			PocoInterface = value
		};
	}

	public ISequenceInteractStage_SetValue ToSetValue()
	{
		return new ISequenceInteractStage_SetValue
		{
			EnterStageEffects = EnterStageEffects,
			InteractPoints = InteractPoints,
			UiTipText = UiTipText,
			IsResetAfterStageEnd = IsResetAfterStageEnd
		};
	}
}
