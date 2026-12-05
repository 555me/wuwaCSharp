using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITraceTracing : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITraceTracing Instance;

	private ITraceTracingGridBoard? _BoardConfigCache;

	private bool _BoardConfigInited;

	private List<ITraceTracingMaxStepRewardRuleItem>? _MaxStepRewardRuleCache;

	private bool _MaxStepRewardRuleInited;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual ETraceTracingImageType ImageResourceType => (ETraceTracingImageType)Instance.ImageResourceType;

	public virtual ITraceTracingGridBoard BoardConfig
	{
		get
		{
			if (_BoardConfigInited)
			{
				return _BoardConfigCache;
			}
			_BoardConfigInited = true;
			_BoardConfigCache = ITraceTracingGridBoard.Create(Instance.BoardConfig);
			return _BoardConfigCache;
		}
	}

	public virtual int StepLimit => Instance.StepLimit;

	public virtual List<ITraceTracingMaxStepRewardRuleItem>? MaxStepRewardRule
	{
		get
		{
			if (_MaxStepRewardRuleInited)
			{
				return _MaxStepRewardRuleCache;
			}
			_MaxStepRewardRuleInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int maxStepRewardRuleLength = Instance.MaxStepRewardRuleLength;
			_MaxStepRewardRuleCache = new List<ITraceTracingMaxStepRewardRuleItem>(maxStepRewardRuleLength);
			for (int i = 0; i < maxStepRewardRuleLength; i++)
			{
				_MaxStepRewardRuleCache.Add(ITraceTracingMaxStepRewardRuleItem.Create(Instance.MaxStepRewardRule(i)));
			}
			return _MaxStepRewardRuleCache;
		}
	}

	public virtual bool? RemainUiAfterCompletion
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.RemainUiAfterCompletion;
		}
	}

	public static ITraceTracing Create(Aki.UniverseEditor.Interface.Fbs.Action.ITraceTracing? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITraceTracing
		{
			Instance = instance.Value
		};
	}
}
