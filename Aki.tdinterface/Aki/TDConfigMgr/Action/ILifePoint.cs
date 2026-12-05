using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILifePoint : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.ILifePoint? FbInstance;

	protected new ILifePoint_SetValue? PocoInterface;

	private ILifePointColorBoard _ColorBoardCache;

	private bool _ColorBoardInited;

	private List<ILifePointMaxStepRewardRuleItem>? _MaxStepRewardRuleCache;

	private bool _MaxStepRewardRuleInited;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ILifePointColorBoard ColorBoard
	{
		get
		{
			if (_ColorBoardInited)
			{
				return _ColorBoardCache;
			}
			_ColorBoardInited = true;
			if (FbInstance != null)
			{
				_ColorBoardCache = ILifePointColorBoard.Create(FbInstance.ColorBoard);
			}
			else
			{
				_ColorBoardCache = PocoInterface?.ColorBoard;
			}
			return _ColorBoardCache;
		}
		set
		{
			GetOrCreatePoco().ColorBoard = value;
			_ColorBoardInited = false;
		}
	}

	public virtual int StepLimit
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StepLimit;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.StepLimit;
		}
		set
		{
			GetOrCreatePoco().StepLimit = value;
		}
	}

	public virtual string TidDesc
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidDesc;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidDesc;
		}
		set
		{
			GetOrCreatePoco().TidDesc = value;
		}
	}

	public virtual List<ILifePointMaxStepRewardRuleItem>? MaxStepRewardRule
	{
		get
		{
			if (_MaxStepRewardRuleInited)
			{
				return _MaxStepRewardRuleCache;
			}
			_MaxStepRewardRuleInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ILifePointMaxStepRewardRuleItem> maxStepRewardRule = FbInstance.MaxStepRewardRule;
				if (maxStepRewardRule != null)
				{
					_MaxStepRewardRuleCache = new List<ILifePointMaxStepRewardRuleItem>(maxStepRewardRule.Count);
					for (int i = 0; i < maxStepRewardRule.Count; i++)
					{
						_MaxStepRewardRuleCache.Add(ILifePointMaxStepRewardRuleItem.Create(maxStepRewardRule[i]));
					}
				}
			}
			else
			{
				_MaxStepRewardRuleCache = PocoInterface?.MaxStepRewardRule;
			}
			return _MaxStepRewardRuleCache;
		}
		set
		{
			GetOrCreatePoco().MaxStepRewardRule = value;
			_MaxStepRewardRuleInited = false;
		}
	}

	public virtual bool? CloseUiAfterCompletion
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CloseUiAfterCompletion;
			}
			return PocoInterface?.CloseUiAfterCompletion;
		}
		set
		{
			GetOrCreatePoco().CloseUiAfterCompletion = value;
		}
	}

	public virtual string? EdTidDesc
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidDesc;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidDesc = value;
		}
	}

	private ILifePoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILifePoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILifePoint_SetValue());
	}

	public static ILifePoint Create(Aki.TDConfigMgr.Action.Fb.ILifePoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILifePoint
		{
			FbInstance = instance
		};
	}

	public static ILifePoint CreateFromSetValue(ILifePoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILifePoint
		{
			PocoInterface = value
		};
	}

	public new ILifePoint_SetValue ToSetValue()
	{
		return new ILifePoint_SetValue
		{
			Type = Type,
			ColorBoard = ColorBoard,
			StepLimit = StepLimit,
			TidDesc = TidDesc,
			MaxStepRewardRule = MaxStepRewardRule,
			CloseUiAfterCompletion = CloseUiAfterCompletion,
			EdTidDesc = EdTidDesc
		};
	}
}
