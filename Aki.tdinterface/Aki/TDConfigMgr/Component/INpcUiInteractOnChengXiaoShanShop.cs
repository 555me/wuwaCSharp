using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcUiInteractOnChengXiaoShanShop : INpcUiInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.INpcUiInteractOnChengXiaoShanShop? FbInstance;

	protected new INpcUiInteractOnChengXiaoShanShop_SetValue? PocoInterface;

	private PlayFlow _EnterFlowCache;

	private bool _EnterFlowInited;

	private PlayFlow _ShopSuccessFlowCache;

	private bool _ShopSuccessFlowInited;

	private PlayFlow _ShopFailedFlowCache;

	private bool _ShopFailedFlowInited;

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

	public virtual string UpgradeSequence
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UpgradeSequence;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.UpgradeSequence;
		}
		set
		{
			GetOrCreatePoco().UpgradeSequence = value;
		}
	}

	public virtual string FinishDeliverySequence
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FinishDeliverySequence;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.FinishDeliverySequence;
		}
		set
		{
			GetOrCreatePoco().FinishDeliverySequence = value;
		}
	}

	public virtual bool? ShowNpcWhilePlayingSequence
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowNpcWhilePlayingSequence;
			}
			return PocoInterface?.ShowNpcWhilePlayingSequence;
		}
		set
		{
			GetOrCreatePoco().ShowNpcWhilePlayingSequence = value;
		}
	}

	private INpcUiInteractOnChengXiaoShanShop_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcUiInteractOnChengXiaoShanShop 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcUiInteractOnChengXiaoShanShop_SetValue());
	}

	public static INpcUiInteractOnChengXiaoShanShop Create(Aki.TDConfigMgr.Component.Fb.INpcUiInteractOnChengXiaoShanShop? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcUiInteractOnChengXiaoShanShop
		{
			FbInstance = instance
		};
	}

	public static INpcUiInteractOnChengXiaoShanShop CreateFromSetValue(INpcUiInteractOnChengXiaoShanShop_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcUiInteractOnChengXiaoShanShop
		{
			PocoInterface = value
		};
	}

	public new INpcUiInteractOnChengXiaoShanShop_SetValue ToSetValue()
	{
		return new INpcUiInteractOnChengXiaoShanShop_SetValue
		{
			Type = Type,
			EnterMontage = EnterMontage,
			StandByMontage = StandByMontage,
			ShopSuccessMontage = ShopSuccessMontage,
			EnterFlow = EnterFlow,
			ShopSuccessFlow = ShopSuccessFlow,
			ShopFailedFlow = ShopFailedFlow,
			UpgradeSequence = UpgradeSequence,
			FinishDeliverySequence = FinishDeliverySequence,
			ShowNpcWhilePlayingSequence = ShowNpcWhilePlayingSequence
		};
	}
}
