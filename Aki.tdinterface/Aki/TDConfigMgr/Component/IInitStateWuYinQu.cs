using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInitStateWuYinQu : IInitState
{
	protected new Aki.TDConfigMgr.Component.Fb.IInitStateWuYinQu? FbInstance;

	protected new IInitStateWuYinQu_SetValue? PocoInterface;

	public override EInitStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInitStateType.Birth;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInitStateWuYinQu_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IInitStateWuYinQu_SetValue());
	}

	public static IInitStateWuYinQu Create(Aki.TDConfigMgr.Component.Fb.IInitStateWuYinQu? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInitStateWuYinQu
		{
			FbInstance = instance
		};
	}

	public static IInitStateWuYinQu CreateFromSetValue(IInitStateWuYinQu_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInitStateWuYinQu
		{
			PocoInterface = value
		};
	}

	public new IInitStateWuYinQu_SetValue ToSetValue()
	{
		return new IInitStateWuYinQu_SetValue
		{
			Type = Type
		};
	}
}
