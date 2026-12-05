using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHonamiStoryCustomLoading : ISpecialCustomLoadingOption
{
	protected new Aki.TDConfigMgr.Action.Fb.IHonamiStoryCustomLoading? FbInstance;

	protected new IHonamiStoryCustomLoading_SetValue? PocoInterface;

	public override ESpecialCustomLoadingType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpecialCustomLoadingType.HonamiStory;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int LoadingId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LoadingId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LoadingId;
		}
		set
		{
			GetOrCreatePoco().LoadingId = value;
		}
	}

	private IHonamiStoryCustomLoading_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHonamiStoryCustomLoading 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHonamiStoryCustomLoading_SetValue());
	}

	public static IHonamiStoryCustomLoading Create(Aki.TDConfigMgr.Action.Fb.IHonamiStoryCustomLoading? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHonamiStoryCustomLoading
		{
			FbInstance = instance
		};
	}

	public static IHonamiStoryCustomLoading CreateFromSetValue(IHonamiStoryCustomLoading_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHonamiStoryCustomLoading
		{
			PocoInterface = value
		};
	}

	public new IHonamiStoryCustomLoading_SetValue ToSetValue()
	{
		return new IHonamiStoryCustomLoading_SetValue
		{
			Type = Type,
			LoadingId = LoadingId
		};
	}
}
