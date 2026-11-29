using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILifePoint : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILifePoint Instance;

	private ILifePointColorBoard? _ColorBoardCache;

	private bool _ColorBoardInited;

	private List<ILifePointMaxStepRewardRuleItem>? _MaxStepRewardRuleCache;

	private bool _MaxStepRewardRuleInited;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual ILifePointColorBoard ColorBoard
	{
		get
		{
			if (_ColorBoardInited)
			{
				return _ColorBoardCache;
			}
			_ColorBoardInited = true;
			_ColorBoardCache = ILifePointColorBoard.Create(Instance.ColorBoard);
			return _ColorBoardCache;
		}
	}

	public virtual int StepLimit => Instance.StepLimit;

	public virtual string TidDesc => Instance.TidDesc;

	public virtual List<ILifePointMaxStepRewardRuleItem>? MaxStepRewardRule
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
			_MaxStepRewardRuleCache = new List<ILifePointMaxStepRewardRuleItem>(maxStepRewardRuleLength);
			for (int i = 0; i < maxStepRewardRuleLength; i++)
			{
				_MaxStepRewardRuleCache.Add(ILifePointMaxStepRewardRuleItem.Create(Instance.MaxStepRewardRule(i)));
			}
			return _MaxStepRewardRuleCache;
		}
	}

	public virtual bool? CloseUiAfterCompletion
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.CloseUiAfterCompletion;
		}
	}

	public virtual string? EdTidDesc => null;

	public static ILifePoint Create(Aki.UniverseEditor.Interface.Fbs.Action.ILifePoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILifePoint
		{
			Instance = instance.Value
		};
	}
}
