using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IICenterTextFadeOut : ICenterTextShowType
{
	protected new Aki.TDConfigMgr.Action.Fb.IICenterTextFadeOut? FbInstance;

	protected new IICenterTextFadeOut_SetValue? PocoInterface;

	public override ECenterTextShowAnim Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECenterTextShowAnim.ShowAll;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float FadeInTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeInTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.FadeInTime;
		}
		set
		{
			GetOrCreatePoco().FadeInTime = value;
		}
	}

	public virtual float FadeOutTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeOutTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.FadeOutTime;
		}
		set
		{
			GetOrCreatePoco().FadeOutTime = value;
		}
	}

	private IICenterTextFadeOut_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IICenterTextFadeOut 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IICenterTextFadeOut_SetValue());
	}

	public static IICenterTextFadeOut Create(Aki.TDConfigMgr.Action.Fb.IICenterTextFadeOut? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IICenterTextFadeOut
		{
			FbInstance = instance
		};
	}

	public static IICenterTextFadeOut CreateFromSetValue(IICenterTextFadeOut_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IICenterTextFadeOut
		{
			PocoInterface = value
		};
	}

	public new IICenterTextFadeOut_SetValue ToSetValue()
	{
		return new IICenterTextFadeOut_SetValue
		{
			Type = Type,
			FadeInTime = FadeInTime,
			FadeOutTime = FadeOutTime
		};
	}
}
