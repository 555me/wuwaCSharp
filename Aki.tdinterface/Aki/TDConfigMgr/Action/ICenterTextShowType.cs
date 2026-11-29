using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICenterTextShowType
{
	protected Aki.TDConfigMgr.Action.Fb.ICenterTextShowType? FbInstance;

	protected ICenterTextShowType_SetValue? PocoInterface;

	public virtual ECenterTextShowAnim Type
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

	private ICenterTextShowType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICenterTextShowType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICenterTextShowType_SetValue());
	}

	public static ICenterTextShowType Create(Aki.TDConfigMgr.Action.Fb.ICenterTextShowType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICenterTextShowType
		{
			FbInstance = instance
		};
	}

	public static ICenterTextShowType CreateFromSetValue(ICenterTextShowType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICenterTextShowType
		{
			PocoInterface = value
		};
	}

	public ICenterTextShowType_SetValue ToSetValue()
	{
		return new ICenterTextShowType_SetValue
		{
			Type = Type
		};
	}
}
