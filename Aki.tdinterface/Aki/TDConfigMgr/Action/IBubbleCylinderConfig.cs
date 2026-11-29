using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBubbleCylinderConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IBubbleCylinderConfig? FbInstance;

	protected IBubbleCylinderConfig_SetValue? PocoInterface;

	public virtual float Radius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Radius;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Radius;
		}
		set
		{
			GetOrCreatePoco().Radius = value;
		}
	}

	public virtual float Height
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Height;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Height;
		}
		set
		{
			GetOrCreatePoco().Height = value;
		}
	}

	private IBubbleCylinderConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBubbleCylinderConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBubbleCylinderConfig_SetValue());
	}

	public static IBubbleCylinderConfig Create(Aki.TDConfigMgr.Action.Fb.IBubbleCylinderConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBubbleCylinderConfig
		{
			FbInstance = instance
		};
	}

	public static IBubbleCylinderConfig CreateFromSetValue(IBubbleCylinderConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBubbleCylinderConfig
		{
			PocoInterface = value
		};
	}

	public IBubbleCylinderConfig_SetValue ToSetValue()
	{
		return new IBubbleCylinderConfig_SetValue
		{
			Radius = Radius,
			Height = Height
		};
	}
}
