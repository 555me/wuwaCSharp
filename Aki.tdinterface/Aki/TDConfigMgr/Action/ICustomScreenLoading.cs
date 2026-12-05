using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICustomScreenLoading : ICustomScreenTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ICustomScreenLoading? FbInstance;

	protected new ICustomScreenLoading_SetValue? PocoInterface;

	private ICustomScreenLoadingCyberpunk _LoadingTypeCache;

	private bool _LoadingTypeInited;

	public override ECustomScreenType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECustomScreenType.Spine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ICustomScreenLoadingCyberpunk LoadingType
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
				_LoadingTypeCache = ICustomScreenLoadingCyberpunk.Create(FbInstance.LoadingType);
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

	private ICustomScreenLoading_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICustomScreenLoading 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICustomScreenLoading_SetValue());
	}

	public static ICustomScreenLoading Create(Aki.TDConfigMgr.Action.Fb.ICustomScreenLoading? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICustomScreenLoading
		{
			FbInstance = instance
		};
	}

	public static ICustomScreenLoading CreateFromSetValue(ICustomScreenLoading_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICustomScreenLoading
		{
			PocoInterface = value
		};
	}

	public new ICustomScreenLoading_SetValue ToSetValue()
	{
		return new ICustomScreenLoading_SetValue
		{
			Type = Type,
			LoadingType = LoadingType
		};
	}
}
