using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ShowMessage : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ShowMessage? FbInstance;

	protected ShowMessage_SetValue? PocoInterface;

	public virtual string Content
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Content;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Content;
		}
		set
		{
			GetOrCreatePoco().Content = value;
		}
	}

	private ShowMessage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ShowMessage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ShowMessage_SetValue());
	}

	public static ShowMessage Create(Aki.TDConfigMgr.Action.Fb.ShowMessage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ShowMessage
		{
			FbInstance = instance
		};
	}

	public static ShowMessage CreateFromSetValue(ShowMessage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ShowMessage
		{
			PocoInterface = value
		};
	}

	public ShowMessage_SetValue ToSetValue()
	{
		return new ShowMessage_SetValue
		{
			Content = Content
		};
	}
}
