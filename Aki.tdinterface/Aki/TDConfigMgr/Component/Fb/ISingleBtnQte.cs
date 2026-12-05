using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISingleBtnQte : IQteType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISingleBtnQte Instance;

	private IQteCallback? _SuccessCallbackCache;

	private bool _SuccessCallbackInited;

	private IQteCallback? _FailureCallbackCache;

	private bool _FailureCallbackInited;

	public override EQteType Type => (EQteType)Instance.Type;

	public override int QteId => Instance.QteId;

	public virtual IQteCallback SuccessCallback
	{
		get
		{
			if (_SuccessCallbackInited)
			{
				return _SuccessCallbackCache;
			}
			_SuccessCallbackInited = true;
			_SuccessCallbackCache = IQteCallback.Create(Instance.SuccessCallback);
			return _SuccessCallbackCache;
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
			_FailureCallbackCache = IQteCallback.Create(Instance.FailureCallback);
			return _FailureCallbackCache;
		}
	}

	public static ISingleBtnQte Create(Aki.UniverseEditor.Interface.Fbs.Component.ISingleBtnQte? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISingleBtnQte
		{
			Instance = instance.Value
		};
	}
}
