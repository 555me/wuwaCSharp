using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISequenceInteractStage
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISequenceInteractStage Instance;

	private List<Aki.TDConfigMgr.Action.IInteractEffect>? _EnterStageEffectsCache;

	private bool _EnterStageEffectsInited;

	private List<IInteractPoint> _InteractPointsCache;

	private bool _InteractPointsInited;

	public virtual List<Aki.TDConfigMgr.Action.IInteractEffect>? EnterStageEffects
	{
		get
		{
			if (_EnterStageEffectsInited)
			{
				return _EnterStageEffectsCache;
			}
			_EnterStageEffectsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			_EnterStageEffectsCache = ActionReadHelper.ReadISequenceInteractStage_EnterStageEffects(Instance);
			return _EnterStageEffectsCache;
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
			int interactPointsLength = Instance.InteractPointsLength;
			_InteractPointsCache = new List<IInteractPoint>(interactPointsLength);
			for (int i = 0; i < interactPointsLength; i++)
			{
				_InteractPointsCache.Add(IInteractPoint.Create(Instance.InteractPoints(i)));
			}
			return _InteractPointsCache;
		}
	}

	public virtual string? UiTipText => Instance.UiTipText;

	public virtual bool? IsResetAfterStageEnd
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsResetAfterStageEnd;
		}
	}

	public static ISequenceInteractStage Create(Aki.UniverseEditor.Interface.Fbs.Action.ISequenceInteractStage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISequenceInteractStage
		{
			Instance = instance.Value
		};
	}
}
