using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IBindingProgressType
{
	protected Aki.TDConfigMgr.Quest.Fb.IBindingProgressType? FbInstance;

	protected IBindingProgressType_SetValue? PocoInterface;

	public virtual EBindingProgressType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBindingProgressType.PlayerHavingItemCount;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IBindingProgressType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBindingProgressType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBindingProgressType_SetValue());
	}

	public static IBindingProgressType Create(Aki.TDConfigMgr.Quest.Fb.IBindingProgressType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBindingProgressType
		{
			FbInstance = instance
		};
	}

	public static IBindingProgressType CreateFromSetValue(IBindingProgressType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBindingProgressType
		{
			PocoInterface = value
		};
	}

	public IBindingProgressType_SetValue ToSetValue()
	{
		return new IBindingProgressType_SetValue
		{
			Type = Type
		};
	}
}
