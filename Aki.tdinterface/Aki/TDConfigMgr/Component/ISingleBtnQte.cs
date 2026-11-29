using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISingleBtnQte : IQteType
{
	protected new Aki.TDConfigMgr.Component.Fb.ISingleBtnQte? FbInstance;

	protected new ISingleBtnQte_SetValue? PocoInterface;

	private IQteCallback _SuccessCallbackCache;

	private bool _SuccessCallbackInited;

	private IQteCallback _FailureCallbackCache;

	private bool _FailureCallbackInited;

	public override EQteType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EQteType.SingleBtn;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override int QteId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.QteId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.QteId;
		}
		set
		{
			GetOrCreatePoco().QteId = value;
		}
	}

	public virtual IQteCallback SuccessCallback
	{
		get
		{
			if (_SuccessCallbackInited)
			{
				return _SuccessCallbackCache;
			}
			_SuccessCallbackInited = true;
			if (FbInstance != null)
			{
				_SuccessCallbackCache = IQteCallback.Create(FbInstance.SuccessCallback);
			}
			else
			{
				_SuccessCallbackCache = PocoInterface?.SuccessCallback;
			}
			return _SuccessCallbackCache;
		}
		set
		{
			GetOrCreatePoco().SuccessCallback = value;
			_SuccessCallbackInited = false;
		}
	}

	public virtual IQteCallback FailureCallback
	{
		get
		{
			if (_FailureCallbackInited)
			{
				return _FailureCallbackCache;
			}
			_FailureCallbackInited = true;
			if (FbInstance != null)
			{
				_FailureCallbackCache = IQteCallback.Create(FbInstance.FailureCallback);
			}
			else
			{
				_FailureCallbackCache = PocoInterface?.FailureCallback;
			}
			return _FailureCallbackCache;
		}
		set
		{
			GetOrCreatePoco().FailureCallback = value;
			_FailureCallbackInited = false;
		}
	}

	private ISingleBtnQte_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISingleBtnQte 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISingleBtnQte_SetValue());
	}

	public static ISingleBtnQte Create(Aki.TDConfigMgr.Component.Fb.ISingleBtnQte? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISingleBtnQte
		{
			FbInstance = instance
		};
	}

	public static ISingleBtnQte CreateFromSetValue(ISingleBtnQte_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISingleBtnQte
		{
			PocoInterface = value
		};
	}

	public new ISingleBtnQte_SetValue ToSetValue()
	{
		return new ISingleBtnQte_SetValue
		{
			Type = Type,
			QteId = QteId,
			SuccessCallback = SuccessCallback,
			FailureCallback = FailureCallback
		};
	}
}
