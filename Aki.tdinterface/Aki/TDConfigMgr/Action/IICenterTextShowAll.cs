using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IICenterTextShowAll : ICenterTextShowType
{
	protected new Aki.TDConfigMgr.Action.Fb.IICenterTextShowAll? FbInstance;

	protected new IICenterTextShowAll_SetValue? PocoInterface;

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

	private IICenterTextShowAll_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IICenterTextShowAll_SetValue());
	}

	public static IICenterTextShowAll Create(Aki.TDConfigMgr.Action.Fb.IICenterTextShowAll? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IICenterTextShowAll
		{
			FbInstance = instance
		};
	}

	public static IICenterTextShowAll CreateFromSetValue(IICenterTextShowAll_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IICenterTextShowAll
		{
			PocoInterface = value
		};
	}

	public new IICenterTextShowAll_SetValue ToSetValue()
	{
		return new IICenterTextShowAll_SetValue
		{
			Type = Type
		};
	}
}
