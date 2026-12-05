using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcUiInteractOnVillageInfr : INpcUiInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.INpcUiInteractOnVillageInfr? FbInstance;

	protected new INpcUiInteractOnVillageInfr_SetValue? PocoInterface;

	private PlayFlow _EnterFlowCache;

	private bool _EnterFlowInited;

	private PlayFlow _DeliverSuccessFlowCache;

	private bool _DeliverSuccessFlowInited;

	private PlayFlow _CompleteFlowCache;

	private bool _CompleteFlowInited;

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

	public virtual IMontageConfig? EnterMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnterMontage;
			}
			return PocoInterface?.EnterMontage;
		}
		set
		{
			GetOrCreatePoco().EnterMontage = value;
		}
	}

	public virtual IMontageConfig? DeliverSuccessMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DeliverSuccessMontage;
			}
			return PocoInterface?.DeliverSuccessMontage;
		}
		set
		{
			GetOrCreatePoco().DeliverSuccessMontage = value;
		}
	}

	public virtual IMontageConfig? CompleteMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CompleteMontage;
			}
			return PocoInterface?.CompleteMontage;
		}
		set
		{
			GetOrCreatePoco().CompleteMontage = value;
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

	public virtual PlayFlow? DeliverSuccessFlow
	{
		get
		{
			if (_DeliverSuccessFlowInited)
			{
				return _DeliverSuccessFlowCache;
			}
			_DeliverSuccessFlowInited = true;
			if (FbInstance != null)
			{
				_DeliverSuccessFlowCache = PlayFlow.Create(FbInstance.DeliverSuccessFlow);
			}
			else
			{
				_DeliverSuccessFlowCache = PocoInterface?.DeliverSuccessFlow;
			}
			return _DeliverSuccessFlowCache;
		}
		set
		{
			GetOrCreatePoco().DeliverSuccessFlow = value;
			_DeliverSuccessFlowInited = false;
		}
	}

	public virtual PlayFlow? CompleteFlow
	{
		get
		{
			if (_CompleteFlowInited)
			{
				return _CompleteFlowCache;
			}
			_CompleteFlowInited = true;
			if (FbInstance != null)
			{
				_CompleteFlowCache = PlayFlow.Create(FbInstance.CompleteFlow);
			}
			else
			{
				_CompleteFlowCache = PocoInterface?.CompleteFlow;
			}
			return _CompleteFlowCache;
		}
		set
		{
			GetOrCreatePoco().CompleteFlow = value;
			_CompleteFlowInited = false;
		}
	}

	private INpcUiInteractOnVillageInfr_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcUiInteractOnVillageInfr 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcUiInteractOnVillageInfr_SetValue());
	}

	public static INpcUiInteractOnVillageInfr Create(Aki.TDConfigMgr.Component.Fb.INpcUiInteractOnVillageInfr? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcUiInteractOnVillageInfr
		{
			FbInstance = instance
		};
	}

	public static INpcUiInteractOnVillageInfr CreateFromSetValue(INpcUiInteractOnVillageInfr_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcUiInteractOnVillageInfr
		{
			PocoInterface = value
		};
	}

	public new INpcUiInteractOnVillageInfr_SetValue ToSetValue()
	{
		return new INpcUiInteractOnVillageInfr_SetValue
		{
			Type = Type,
			EnterMontage = EnterMontage,
			DeliverSuccessMontage = DeliverSuccessMontage,
			CompleteMontage = CompleteMontage,
			EnterFlow = EnterFlow,
			DeliverSuccessFlow = DeliverSuccessFlow,
			CompleteFlow = CompleteFlow
		};
	}
}
