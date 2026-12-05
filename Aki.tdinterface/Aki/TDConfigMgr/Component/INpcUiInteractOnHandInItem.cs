using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcUiInteractOnHandInItem : INpcUiInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.INpcUiInteractOnHandInItem? FbInstance;

	protected new INpcUiInteractOnHandInItem_SetValue? PocoInterface;

	private PlayFlow _EnterFlowCache;

	private bool _EnterFlowInited;

	private PlayFlow _HandInFailedFlowCache;

	private bool _HandInFailedFlowInited;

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

	public virtual string HandInFailedMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HandInFailedMontage;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.HandInFailedMontage;
		}
		set
		{
			GetOrCreatePoco().HandInFailedMontage = value;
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

	public virtual PlayFlow? HandInFailedFlow
	{
		get
		{
			if (_HandInFailedFlowInited)
			{
				return _HandInFailedFlowCache;
			}
			_HandInFailedFlowInited = true;
			if (FbInstance != null)
			{
				_HandInFailedFlowCache = PlayFlow.Create(FbInstance.HandInFailedFlow);
			}
			else
			{
				_HandInFailedFlowCache = PocoInterface?.HandInFailedFlow;
			}
			return _HandInFailedFlowCache;
		}
		set
		{
			GetOrCreatePoco().HandInFailedFlow = value;
			_HandInFailedFlowInited = false;
		}
	}

	private INpcUiInteractOnHandInItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcUiInteractOnHandInItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcUiInteractOnHandInItem_SetValue());
	}

	public static INpcUiInteractOnHandInItem Create(Aki.TDConfigMgr.Component.Fb.INpcUiInteractOnHandInItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcUiInteractOnHandInItem
		{
			FbInstance = instance
		};
	}

	public static INpcUiInteractOnHandInItem CreateFromSetValue(INpcUiInteractOnHandInItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcUiInteractOnHandInItem
		{
			PocoInterface = value
		};
	}

	public new INpcUiInteractOnHandInItem_SetValue ToSetValue()
	{
		return new INpcUiInteractOnHandInItem_SetValue
		{
			Type = Type,
			EnterMontage = EnterMontage,
			StandByMontage = StandByMontage,
			HandInFailedMontage = HandInFailedMontage,
			EnterFlow = EnterFlow,
			HandInFailedFlow = HandInFailedFlow
		};
	}
}
