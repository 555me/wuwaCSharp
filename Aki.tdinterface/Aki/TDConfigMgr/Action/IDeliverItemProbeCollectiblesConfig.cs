using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDeliverItemProbeCollectiblesConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IDeliverItemProbeCollectiblesConfig? FbInstance;

	protected IDeliverItemProbeCollectiblesConfig_SetValue? PocoInterface;

	private IHandInItemViewStyle _ViewStyleCache;

	private bool _ViewStyleInited;

	public virtual IHandInItemViewStyle ViewStyle
	{
		get
		{
			if (_ViewStyleInited)
			{
				return _ViewStyleCache;
			}
			_ViewStyleInited = true;
			if (FbInstance != null)
			{
				_ViewStyleCache = IHandInItemViewStyle.Create(FbInstance.ViewStyle);
			}
			else
			{
				_ViewStyleCache = PocoInterface?.ViewStyle;
			}
			return _ViewStyleCache;
		}
		set
		{
			GetOrCreatePoco().ViewStyle = value;
			_ViewStyleInited = false;
		}
	}

	public virtual int CollectiblesDetectionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CollectiblesDetectionId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CollectiblesDetectionId;
		}
		set
		{
			GetOrCreatePoco().CollectiblesDetectionId = value;
		}
	}

	private IDeliverItemProbeCollectiblesConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDeliverItemProbeCollectiblesConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDeliverItemProbeCollectiblesConfig_SetValue());
	}

	public static IDeliverItemProbeCollectiblesConfig Create(Aki.TDConfigMgr.Action.Fb.IDeliverItemProbeCollectiblesConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDeliverItemProbeCollectiblesConfig
		{
			FbInstance = instance
		};
	}

	public static IDeliverItemProbeCollectiblesConfig CreateFromSetValue(IDeliverItemProbeCollectiblesConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDeliverItemProbeCollectiblesConfig
		{
			PocoInterface = value
		};
	}

	public IDeliverItemProbeCollectiblesConfig_SetValue ToSetValue()
	{
		return new IDeliverItemProbeCollectiblesConfig_SetValue
		{
			ViewStyle = ViewStyle,
			CollectiblesDetectionId = CollectiblesDetectionId
		};
	}
}
