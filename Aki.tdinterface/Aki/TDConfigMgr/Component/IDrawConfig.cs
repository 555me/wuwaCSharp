using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDrawConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IDrawConfig? FbInstance;

	protected IDrawConfig_SetValue? PocoInterface;

	public virtual int DrawDelay
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DrawDelay;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DrawDelay;
		}
		set
		{
			GetOrCreatePoco().DrawDelay = value;
		}
	}

	public virtual int DrawTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DrawTime;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DrawTime;
		}
		set
		{
			GetOrCreatePoco().DrawTime = value;
		}
	}

	public virtual int DrawAlignTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DrawAlignTime;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DrawAlignTime;
		}
		set
		{
			GetOrCreatePoco().DrawAlignTime = value;
		}
	}

	public virtual int DrawAlignHeight
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DrawAlignHeight;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DrawAlignHeight;
		}
		set
		{
			GetOrCreatePoco().DrawAlignHeight = value;
		}
	}

	public virtual string DrawCameraShake
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DrawCameraShake;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.DrawCameraShake;
		}
		set
		{
			GetOrCreatePoco().DrawCameraShake = value;
		}
	}

	private IDrawConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDrawConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDrawConfig_SetValue());
	}

	public static IDrawConfig Create(Aki.TDConfigMgr.Component.Fb.IDrawConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDrawConfig
		{
			FbInstance = instance
		};
	}

	public static IDrawConfig CreateFromSetValue(IDrawConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDrawConfig
		{
			PocoInterface = value
		};
	}

	public IDrawConfig_SetValue ToSetValue()
	{
		return new IDrawConfig_SetValue
		{
			DrawDelay = DrawDelay,
			DrawTime = DrawTime,
			DrawAlignTime = DrawAlignTime,
			DrawAlignHeight = DrawAlignHeight,
			DrawCameraShake = DrawCameraShake
		};
	}
}
