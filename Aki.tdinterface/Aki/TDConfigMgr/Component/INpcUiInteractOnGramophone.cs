using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcUiInteractOnGramophone : INpcUiInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.INpcUiInteractOnGramophone? FbInstance;

	protected new INpcUiInteractOnGramophone_SetValue? PocoInterface;

	private PlayFlow _EnterFlowCache;

	private bool _EnterFlowInited;

	private PlayFlow _FailedFlowCache;

	private bool _FailedFlowInited;

	private PlayFlow _SuccessFlowCache;

	private bool _SuccessFlowInited;

	public override ENpcUiInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcUiInteractType.HandInItem;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string EnterMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnterMontage;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EnterMontage;
		}
		set
		{
			GetOrCreatePoco().EnterMontage = value;
		}
	}

	public virtual string StandByMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StandByMontage;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.StandByMontage;
		}
		set
		{
			GetOrCreatePoco().StandByMontage = value;
		}
	}

	public virtual string SwitchMusicMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SwitchMusicMontage;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SwitchMusicMontage;
		}
		set
		{
			GetOrCreatePoco().SwitchMusicMontage = value;
		}
	}

	public virtual string ExitMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExitMontage;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ExitMontage;
		}
		set
		{
			GetOrCreatePoco().ExitMontage = value;
		}
	}

	public virtual PlayFlow? EnterFlow
	{
		get
		{
			if (_EnterFlowInited)
			{
				return _EnterFlowCache;
			}
			_EnterFlowInited = true;
			if (FbInstance != null)
			{
				_EnterFlowCache = PlayFlow.Create(FbInstance.EnterFlow);
			}
			else
			{
				_EnterFlowCache = PocoInterface?.EnterFlow;
			}
			return _EnterFlowCache;
		}
		set
		{
			GetOrCreatePoco().EnterFlow = value;
			_EnterFlowInited = false;
		}
	}

	public virtual PlayFlow? FailedFlow
	{
		get
		{
			if (_FailedFlowInited)
			{
				return _FailedFlowCache;
			}
			_FailedFlowInited = true;
			if (FbInstance != null)
			{
				_FailedFlowCache = PlayFlow.Create(FbInstance.FailedFlow);
			}
			else
			{
				_FailedFlowCache = PocoInterface?.FailedFlow;
			}
			return _FailedFlowCache;
		}
		set
		{
			GetOrCreatePoco().FailedFlow = value;
			_FailedFlowInited = false;
		}
	}

	public virtual PlayFlow? SuccessFlow
	{
		get
		{
			if (_SuccessFlowInited)
			{
				return _SuccessFlowCache;
			}
			_SuccessFlowInited = true;
			if (FbInstance != null)
			{
				_SuccessFlowCache = PlayFlow.Create(FbInstance.SuccessFlow);
			}
			else
			{
				_SuccessFlowCache = PocoInterface?.SuccessFlow;
			}
			return _SuccessFlowCache;
		}
		set
		{
			GetOrCreatePoco().SuccessFlow = value;
			_SuccessFlowInited = false;
		}
	}

	private INpcUiInteractOnGramophone_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcUiInteractOnGramophone 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcUiInteractOnGramophone_SetValue());
	}

	public static INpcUiInteractOnGramophone Create(Aki.TDConfigMgr.Component.Fb.INpcUiInteractOnGramophone? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcUiInteractOnGramophone
		{
			FbInstance = instance
		};
	}

	public static INpcUiInteractOnGramophone CreateFromSetValue(INpcUiInteractOnGramophone_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcUiInteractOnGramophone
		{
			PocoInterface = value
		};
	}

	public new INpcUiInteractOnGramophone_SetValue ToSetValue()
	{
		return new INpcUiInteractOnGramophone_SetValue
		{
			Type = Type,
			EnterMontage = EnterMontage,
			StandByMontage = StandByMontage,
			SwitchMusicMontage = SwitchMusicMontage,
			ExitMontage = ExitMontage,
			EnterFlow = EnterFlow,
			FailedFlow = FailedFlow,
			SuccessFlow = SuccessFlow
		};
	}
}
