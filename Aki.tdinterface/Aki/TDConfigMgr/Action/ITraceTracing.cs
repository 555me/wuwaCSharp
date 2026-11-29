using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITraceTracing : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.ITraceTracing? FbInstance;

	protected new ITraceTracing_SetValue? PocoInterface;

	private ITraceTracingGridBoard _BoardConfigCache;

	private bool _BoardConfigInited;

	private List<ITraceTracingMaxStepRewardRuleItem>? _MaxStepRewardRuleCache;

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

	public virtual ETraceTracingImageType ImageResourceType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ImageResourceType;
			}
			if (PocoInterface == null)
			{
				return (ETraceTracingImageType)0;
			}
			return PocoInterface.ImageResourceType;
		}
		set
		{
			GetOrCreatePoco().ImageResourceType = value;
		}
	}

	public virtual ITraceTracingGridBoard BoardConfig
	{
		get
		{
			if (_BoardConfigInited)
			{
				return _BoardConfigCache;
			}
			_BoardConfigInited = true;
			if (FbInstance != null)
			{
				_BoardConfigCache = ITraceTracingGridBoard.Create(FbInstance.BoardConfig);
			}
			else
			{
				_BoardConfigCache = PocoInterface?.BoardConfig;
			}
			return _BoardConfigCache;
		}
		set
		{
			GetOrCreatePoco().BoardConfig = value;
			_BoardConfigInited = false;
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

	public virtual List<ITraceTracingMaxStepRewardRuleItem>? MaxStepRewardRule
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
				List<Aki.TDConfigMgr.Action.Fb.ITraceTracingMaxStepRewardRuleItem> maxStepRewardRule = FbInstance.MaxStepRewardRule;
				if (maxStepRewardRule != null)
				{
					_MaxStepRewardRuleCache = new List<ITraceTracingMaxStepRewardRuleItem>(maxStepRewardRule.Count);
					for (int i = 0; i < maxStepRewardRule.Count; i++)
					{
						_MaxStepRewardRuleCache.Add(ITraceTracingMaxStepRewardRuleItem.Create(maxStepRewardRule[i]));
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

	public virtual bool? RemainUiAfterCompletion
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RemainUiAfterCompletion;
			}
			return PocoInterface?.RemainUiAfterCompletion;
		}
		set
		{
			GetOrCreatePoco().RemainUiAfterCompletion = value;
		}
	}

	private ITraceTracing_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITraceTracing 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITraceTracing_SetValue());
	}

	public static ITraceTracing Create(Aki.TDConfigMgr.Action.Fb.ITraceTracing? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITraceTracing
		{
			FbInstance = instance
		};
	}

	public static ITraceTracing CreateFromSetValue(ITraceTracing_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITraceTracing
		{
			PocoInterface = value
		};
	}

	public new ITraceTracing_SetValue ToSetValue()
	{
		return new ITraceTracing_SetValue
		{
			Type = Type,
			ImageResourceType = ImageResourceType,
			BoardConfig = BoardConfig,
			StepLimit = StepLimit,
			MaxStepRewardRule = MaxStepRewardRule,
			RemainUiAfterCompletion = RemainUiAfterCompletion
		};
	}
}
