using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionHintText
{
	protected Aki.TDConfigMgr.Action.Fb.ITalkOptionHintText? FbInstance;

	protected ITalkOptionHintText_SetValue? PocoInterface;

	public virtual ETalkOptionHintTextStyle Style
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Style;
			}
			if (PocoInterface == null)
			{
				return ETalkOptionHintTextStyle.FloatingBottomLeft;
			}
			return PocoInterface.Style;
		}
		set
		{
			GetOrCreatePoco().Style = value;
		}
	}

	public virtual string TextKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TextKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TextKey;
		}
		set
		{
			GetOrCreatePoco().TextKey = value;
		}
	}

	private ITalkOptionHintText_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOptionHintText_SetValue());
	}

	public static ITalkOptionHintText Create(Aki.TDConfigMgr.Action.Fb.ITalkOptionHintText? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOptionHintText
		{
			FbInstance = instance
		};
	}

	public static ITalkOptionHintText CreateFromSetValue(ITalkOptionHintText_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOptionHintText
		{
			PocoInterface = value
		};
	}

	public ITalkOptionHintText_SetValue ToSetValue()
	{
		return new ITalkOptionHintText_SetValue
		{
			Style = Style,
			TextKey = TextKey
		};
	}
}
