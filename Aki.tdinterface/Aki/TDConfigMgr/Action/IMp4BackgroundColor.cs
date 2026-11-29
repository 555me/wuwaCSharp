using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMp4BackgroundColor
{
	protected Aki.TDConfigMgr.Action.Fb.IMp4BackgroundColor? FbInstance;

	protected IMp4BackgroundColor_SetValue? PocoInterface;

	public virtual EMp4BackgroundColor FadeIn
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeIn;
			}
			if (PocoInterface == null)
			{
				return EMp4BackgroundColor.Black;
			}
			return PocoInterface.FadeIn;
		}
		set
		{
			GetOrCreatePoco().FadeIn = value;
		}
	}

	public virtual EMp4BackgroundColor FadeOut
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeOut;
			}
			if (PocoInterface == null)
			{
				return EMp4BackgroundColor.Black;
			}
			return PocoInterface.FadeOut;
		}
		set
		{
			GetOrCreatePoco().FadeOut = value;
		}
	}

	private IMp4BackgroundColor_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMp4BackgroundColor 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMp4BackgroundColor_SetValue());
	}

	public static IMp4BackgroundColor Create(Aki.TDConfigMgr.Action.Fb.IMp4BackgroundColor? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMp4BackgroundColor
		{
			FbInstance = instance
		};
	}

	public static IMp4BackgroundColor CreateFromSetValue(IMp4BackgroundColor_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMp4BackgroundColor
		{
			PocoInterface = value
		};
	}

	public IMp4BackgroundColor_SetValue ToSetValue()
	{
		return new IMp4BackgroundColor_SetValue
		{
			FadeIn = FadeIn,
			FadeOut = FadeOut
		};
	}
}
