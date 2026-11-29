using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISlideConfig : ISportConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ISlideConfig? FbInstance;

	protected new ISlideConfig_SetValue? PocoInterface;

	public override ESportStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESportStateType.Slide;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int SlideId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SlideId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SlideId;
		}
		set
		{
			GetOrCreatePoco().SlideId = value;
		}
	}

	private ISlideConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISlideConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISlideConfig_SetValue());
	}

	public static ISlideConfig Create(Aki.TDConfigMgr.Action.Fb.ISlideConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISlideConfig
		{
			FbInstance = instance
		};
	}

	public static ISlideConfig CreateFromSetValue(ISlideConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISlideConfig
		{
			PocoInterface = value
		};
	}

	public new ISlideConfig_SetValue ToSetValue()
	{
		return new ISlideConfig_SetValue
		{
			Type = Type,
			SlideId = SlideId
		};
	}
}
