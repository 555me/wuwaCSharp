using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISceneTextGuideUiScaleConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ISceneTextGuideUiScaleConfig? FbInstance;

	protected ISceneTextGuideUiScaleConfig_SetValue? PocoInterface;

	public virtual int MinDist
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinDist;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MinDist;
		}
		set
		{
			GetOrCreatePoco().MinDist = value;
		}
	}

	public virtual int MaxDist
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxDist;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MaxDist;
		}
		set
		{
			GetOrCreatePoco().MaxDist = value;
		}
	}

	public virtual float MinScale
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinScale;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MinScale;
		}
		set
		{
			GetOrCreatePoco().MinScale = value;
		}
	}

	public virtual float MaxScale
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxScale;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MaxScale;
		}
		set
		{
			GetOrCreatePoco().MaxScale = value;
		}
	}

	public virtual ESceneTextGuideUiScaleType ScaleType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ScaleType;
			}
			if (PocoInterface == null)
			{
				return ESceneTextGuideUiScaleType.FarBigNearSmall;
			}
			return PocoInterface.ScaleType;
		}
		set
		{
			GetOrCreatePoco().ScaleType = value;
		}
	}

	private ISceneTextGuideUiScaleConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneTextGuideUiScaleConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneTextGuideUiScaleConfig_SetValue());
	}

	public static ISceneTextGuideUiScaleConfig Create(Aki.TDConfigMgr.Component.Fb.ISceneTextGuideUiScaleConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneTextGuideUiScaleConfig
		{
			FbInstance = instance
		};
	}

	public static ISceneTextGuideUiScaleConfig CreateFromSetValue(ISceneTextGuideUiScaleConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneTextGuideUiScaleConfig
		{
			PocoInterface = value
		};
	}

	public ISceneTextGuideUiScaleConfig_SetValue ToSetValue()
	{
		return new ISceneTextGuideUiScaleConfig_SetValue
		{
			MinDist = MinDist,
			MaxDist = MaxDist,
			MinScale = MinScale,
			MaxScale = MaxScale,
			ScaleType = ScaleType
		};
	}
}
