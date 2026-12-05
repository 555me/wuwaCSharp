using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcUiInteractOnSoundBox35 : INpcUiInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.INpcUiInteractOnSoundBox35? FbInstance;

	protected new INpcUiInteractOnSoundBox35_SetValue? PocoInterface;

	private PlayFlow _EnterFlowCache;

	private bool _EnterFlowInited;

	private PlayFlow _ShopSuccessFlowCache;

	private bool _ShopSuccessFlowInited;

	private PlayFlow _ShopFailedFlowCache;

	private bool _ShopFailedFlowInited;

	private PlayFlow _UpgradeFlowCache;

	private bool _UpgradeFlowInited;

	private PlayFlow _ExitFlowCache;

	private bool _ExitFlowInited;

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

	public virtual string ShopSuccessMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShopSuccessMontage;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ShopSuccessMontage;
		}
		set
		{
			GetOrCreatePoco().ShopSuccessMontage = value;
		}
	}

	public virtual PlayFlow EnterFlow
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

	public virtual PlayFlow ShopSuccessFlow
	{
		get
		{
			if (_ShopSuccessFlowInited)
			{
				return _ShopSuccessFlowCache;
			}
			_ShopSuccessFlowInited = true;
			if (FbInstance != null)
			{
				_ShopSuccessFlowCache = PlayFlow.Create(FbInstance.ShopSuccessFlow);
			}
			else
			{
				_ShopSuccessFlowCache = PocoInterface?.ShopSuccessFlow;
			}
			return _ShopSuccessFlowCache;
		}
		set
		{
			GetOrCreatePoco().ShopSuccessFlow = value;
			_ShopSuccessFlowInited = false;
		}
	}

	public virtual PlayFlow ShopFailedFlow
	{
		get
		{
			if (_ShopFailedFlowInited)
			{
				return _ShopFailedFlowCache;
			}
			_ShopFailedFlowInited = true;
			if (FbInstance != null)
			{
				_ShopFailedFlowCache = PlayFlow.Create(FbInstance.ShopFailedFlow);
			}
			else
			{
				_ShopFailedFlowCache = PocoInterface?.ShopFailedFlow;
			}
			return _ShopFailedFlowCache;
		}
		set
		{
			GetOrCreatePoco().ShopFailedFlow = value;
			_ShopFailedFlowInited = false;
		}
	}

	public virtual string? UpgradeSequence
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UpgradeSequence;
			}
			return PocoInterface?.UpgradeSequence;
		}
		set
		{
			GetOrCreatePoco().UpgradeSequence = value;
		}
	}

	public virtual PlayFlow? UpgradeFlow
	{
		get
		{
			if (_UpgradeFlowInited)
			{
				return _UpgradeFlowCache;
			}
			_UpgradeFlowInited = true;
			if (FbInstance != null)
			{
				_UpgradeFlowCache = PlayFlow.Create(FbInstance.UpgradeFlow);
			}
			else
			{
				_UpgradeFlowCache = PocoInterface?.UpgradeFlow;
			}
			return _UpgradeFlowCache;
		}
		set
		{
			GetOrCreatePoco().UpgradeFlow = value;
			_UpgradeFlowInited = false;
		}
	}

	public virtual IMontageConfig? ExitMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExitMontage;
			}
			return PocoInterface?.ExitMontage;
		}
		set
		{
			GetOrCreatePoco().ExitMontage = value;
		}
	}

	public virtual PlayFlow? ExitFlow
	{
		get
		{
			if (_ExitFlowInited)
			{
				return _ExitFlowCache;
			}
			_ExitFlowInited = true;
			if (FbInstance != null)
			{
				_ExitFlowCache = PlayFlow.Create(FbInstance.ExitFlow);
			}
			else
			{
				_ExitFlowCache = PocoInterface?.ExitFlow;
			}
			return _ExitFlowCache;
		}
		set
		{
			GetOrCreatePoco().ExitFlow = value;
			_ExitFlowInited = false;
		}
	}

	private INpcUiInteractOnSoundBox35_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcUiInteractOnSoundBox35 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcUiInteractOnSoundBox35_SetValue());
	}

	public static INpcUiInteractOnSoundBox35 Create(Aki.TDConfigMgr.Component.Fb.INpcUiInteractOnSoundBox35? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcUiInteractOnSoundBox35
		{
			FbInstance = instance
		};
	}

	public static INpcUiInteractOnSoundBox35 CreateFromSetValue(INpcUiInteractOnSoundBox35_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcUiInteractOnSoundBox35
		{
			PocoInterface = value
		};
	}

	public new INpcUiInteractOnSoundBox35_SetValue ToSetValue()
	{
		return new INpcUiInteractOnSoundBox35_SetValue
		{
			Type = Type,
			EnterMontage = EnterMontage,
			StandByMontage = StandByMontage,
			ShopSuccessMontage = ShopSuccessMontage,
			EnterFlow = EnterFlow,
			ShopSuccessFlow = ShopSuccessFlow,
			ShopFailedFlow = ShopFailedFlow,
			UpgradeSequence = UpgradeSequence,
			UpgradeFlow = UpgradeFlow,
			ExitMontage = ExitMontage,
			ExitFlow = ExitFlow
		};
	}
}
