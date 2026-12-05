using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcUiInteractOnChengXiaoShanShop : INpcUiInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcUiInteractOnChengXiaoShanShop Instance;

	private PlayFlow? _EnterFlowCache;

	private bool _EnterFlowInited;

	private PlayFlow? _ShopSuccessFlowCache;

	private bool _ShopSuccessFlowInited;

	private PlayFlow? _ShopFailedFlowCache;

	private bool _ShopFailedFlowInited;

	public override ENpcUiInteractType Type => (ENpcUiInteractType)Instance.Type;

	public virtual string EnterMontage => Instance.EnterMontage;

	public virtual string StandByMontage => Instance.StandByMontage;

	public virtual string ShopSuccessMontage => Instance.ShopSuccessMontage;

	public virtual PlayFlow EnterFlow
	{
		get
		{
			if (_EnterFlowInited)
			{
				return _EnterFlowCache;
			}
			_EnterFlowInited = true;
			_EnterFlowCache = PlayFlow.Create(Instance.EnterFlow);
			return _EnterFlowCache;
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
			_ShopSuccessFlowCache = PlayFlow.Create(Instance.ShopSuccessFlow);
			return _ShopSuccessFlowCache;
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
			_ShopFailedFlowCache = PlayFlow.Create(Instance.ShopFailedFlow);
			return _ShopFailedFlowCache;
		}
	}

	public virtual string UpgradeSequence => Instance.UpgradeSequence;

	public virtual string FinishDeliverySequence => Instance.FinishDeliverySequence;

	public virtual bool? ShowNpcWhilePlayingSequence
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ShowNpcWhilePlayingSequence;
		}
	}

	public static INpcUiInteractOnChengXiaoShanShop Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcUiInteractOnChengXiaoShanShop? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcUiInteractOnChengXiaoShanShop
		{
			Instance = instance.Value
		};
	}
}
