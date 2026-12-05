using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBubbleRangeCylinderConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IBubbleRangeCylinderConfig? FbInstance;

	protected IBubbleRangeCylinderConfig_SetValue? PocoInterface;

	private IBubbleCylinderConfig _InnerConfigCache;

	private bool _InnerConfigInited;

	private IBubbleCylinderConfig _OuterConfigCache;

	private bool _OuterConfigInited;

	public virtual IBubbleCylinderConfig InnerConfig
	{
		get
		{
			if (_InnerConfigInited)
			{
				return _InnerConfigCache;
			}
			_InnerConfigInited = true;
			if (FbInstance != null)
			{
				_InnerConfigCache = IBubbleCylinderConfig.Create(FbInstance.InnerConfig);
			}
			else
			{
				_InnerConfigCache = PocoInterface?.InnerConfig;
			}
			return _InnerConfigCache;
		}
		set
		{
			GetOrCreatePoco().InnerConfig = value;
			_InnerConfigInited = false;
		}
	}

	public virtual IBubbleCylinderConfig OuterConfig
	{
		get
		{
			if (_OuterConfigInited)
			{
				return _OuterConfigCache;
			}
			_OuterConfigInited = true;
			if (FbInstance != null)
			{
				_OuterConfigCache = IBubbleCylinderConfig.Create(FbInstance.OuterConfig);
			}
			else
			{
				_OuterConfigCache = PocoInterface?.OuterConfig;
			}
			return _OuterConfigCache;
		}
		set
		{
			GetOrCreatePoco().OuterConfig = value;
			_OuterConfigInited = false;
		}
	}

	private IBubbleRangeCylinderConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBubbleRangeCylinderConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBubbleRangeCylinderConfig_SetValue());
	}

	public static IBubbleRangeCylinderConfig Create(Aki.TDConfigMgr.Action.Fb.IBubbleRangeCylinderConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBubbleRangeCylinderConfig
		{
			FbInstance = instance
		};
	}

	public static IBubbleRangeCylinderConfig CreateFromSetValue(IBubbleRangeCylinderConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBubbleRangeCylinderConfig
		{
			PocoInterface = value
		};
	}

	public IBubbleRangeCylinderConfig_SetValue ToSetValue()
	{
		return new IBubbleRangeCylinderConfig_SetValue
		{
			InnerConfig = InnerConfig,
			OuterConfig = OuterConfig
		};
	}
}
