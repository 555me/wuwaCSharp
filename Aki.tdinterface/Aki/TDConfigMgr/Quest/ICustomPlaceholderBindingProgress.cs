using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ICustomPlaceholderBindingProgress
{
	protected Aki.TDConfigMgr.Quest.Fb.ICustomPlaceholderBindingProgress? FbInstance;

	protected ICustomPlaceholderBindingProgress_SetValue? PocoInterface;

	private IPlayerHavingItemCount _BindingProgressTypeCache;

	private bool _BindingProgressTypeInited;

	public virtual string PlaceHolderName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlaceHolderName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.PlaceHolderName;
		}
		set
		{
			GetOrCreatePoco().PlaceHolderName = value;
		}
	}

	public virtual IPlayerHavingItemCount BindingProgressType
	{
		get
		{
			if (_BindingProgressTypeInited)
			{
				return _BindingProgressTypeCache;
			}
			_BindingProgressTypeInited = true;
			if (FbInstance != null)
			{
				_BindingProgressTypeCache = IPlayerHavingItemCount.Create(FbInstance.BindingProgressType);
			}
			else
			{
				_BindingProgressTypeCache = PocoInterface?.BindingProgressType;
			}
			return _BindingProgressTypeCache;
		}
		set
		{
			GetOrCreatePoco().BindingProgressType = value;
			_BindingProgressTypeInited = false;
		}
	}

	private ICustomPlaceholderBindingProgress_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICustomPlaceholderBindingProgress 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICustomPlaceholderBindingProgress_SetValue());
	}

	public static ICustomPlaceholderBindingProgress Create(Aki.TDConfigMgr.Quest.Fb.ICustomPlaceholderBindingProgress? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICustomPlaceholderBindingProgress
		{
			FbInstance = instance
		};
	}

	public static ICustomPlaceholderBindingProgress CreateFromSetValue(ICustomPlaceholderBindingProgress_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICustomPlaceholderBindingProgress
		{
			PocoInterface = value
		};
	}

	public ICustomPlaceholderBindingProgress_SetValue ToSetValue()
	{
		return new ICustomPlaceholderBindingProgress_SetValue
		{
			PlaceHolderName = PlaceHolderName,
			BindingProgressType = BindingProgressType
		};
	}
}
