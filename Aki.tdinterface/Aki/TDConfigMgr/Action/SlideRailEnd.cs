using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SlideRailEnd : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SlideRailEnd? FbInstance;

	protected SlideRailEnd_SetValue? PocoInterface;

	public virtual ISlideRailEndType EndTarget
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EndTarget;
			}
			return PocoInterface?.EndTarget;
		}
		set
		{
			GetOrCreatePoco().EndTarget = value;
		}
	}

	private SlideRailEnd_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new SlideRailEnd_SetValue());
	}

	public static SlideRailEnd Create(Aki.TDConfigMgr.Action.Fb.SlideRailEnd? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SlideRailEnd
		{
			FbInstance = instance
		};
	}

	public static SlideRailEnd CreateFromSetValue(SlideRailEnd_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SlideRailEnd
		{
			PocoInterface = value
		};
	}

	public SlideRailEnd_SetValue ToSetValue()
	{
		return new SlideRailEnd_SetValue
		{
			EndTarget = EndTarget
		};
	}
}
