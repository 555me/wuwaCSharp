using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeInteractOptionText : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeInteractOptionText? FbInstance;

	protected ChangeInteractOptionText_SetValue? PocoInterface;

	public virtual string? TidContent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidContent;
			}
			return PocoInterface?.TidContent;
		}
		set
		{
			GetOrCreatePoco().TidContent = value;
		}
	}

	public virtual string? EdTidContent
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidContent;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidContent = value;
		}
	}

	private ChangeInteractOptionText_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeInteractOptionText 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeInteractOptionText_SetValue());
	}

	public static ChangeInteractOptionText Create(Aki.TDConfigMgr.Action.Fb.ChangeInteractOptionText? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeInteractOptionText
		{
			FbInstance = instance
		};
	}

	public static ChangeInteractOptionText CreateFromSetValue(ChangeInteractOptionText_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeInteractOptionText
		{
			PocoInterface = value
		};
	}

	public ChangeInteractOptionText_SetValue ToSetValue()
	{
		return new ChangeInteractOptionText_SetValue
		{
			TidContent = TidContent,
			EdTidContent = EdTidContent
		};
	}
}
