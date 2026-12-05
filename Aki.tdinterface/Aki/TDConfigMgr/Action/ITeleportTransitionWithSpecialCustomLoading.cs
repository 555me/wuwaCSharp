using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeleportTransitionWithSpecialCustomLoading : ITeleportTransitionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithSpecialCustomLoading? FbInstance;

	protected new ITeleportTransitionWithSpecialCustomLoading_SetValue? PocoInterface;

	private IHonamiStoryCustomLoading _LoadingTypeCache;

	private bool _LoadingTypeInited;

	public override ETeleportTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IHonamiStoryCustomLoading LoadingType
	{
		get
		{
			if (_LoadingTypeInited)
			{
				return _LoadingTypeCache;
			}
			_LoadingTypeInited = true;
			if (FbInstance != null)
			{
				_LoadingTypeCache = IHonamiStoryCustomLoading.Create(FbInstance.LoadingType);
			}
			else
			{
				_LoadingTypeCache = PocoInterface?.LoadingType;
			}
			return _LoadingTypeCache;
		}
		set
		{
			GetOrCreatePoco().LoadingType = value;
			_LoadingTypeInited = false;
		}
	}

	private ITeleportTransitionWithSpecialCustomLoading_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleportTransitionWithSpecialCustomLoading 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleportTransitionWithSpecialCustomLoading_SetValue());
	}

	public static ITeleportTransitionWithSpecialCustomLoading Create(Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithSpecialCustomLoading? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleportTransitionWithSpecialCustomLoading
		{
			FbInstance = instance
		};
	}

	public static ITeleportTransitionWithSpecialCustomLoading CreateFromSetValue(ITeleportTransitionWithSpecialCustomLoading_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleportTransitionWithSpecialCustomLoading
		{
			PocoInterface = value
		};
	}

	public new ITeleportTransitionWithSpecialCustomLoading_SetValue ToSetValue()
	{
		return new ITeleportTransitionWithSpecialCustomLoading_SetValue
		{
			Type = Type,
			LoadingType = LoadingType
		};
	}
}
