using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHeadStyleVoiceOnly : IHeadStyle
{
	protected new Aki.TDConfigMgr.Action.Fb.IHeadStyleVoiceOnly? FbInstance;

	protected new IHeadStyleVoiceOnly_SetValue? PocoInterface;

	public override EHeadStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHeadStyle.Normal;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int WhoId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WhoId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.WhoId;
		}
		set
		{
			GetOrCreatePoco().WhoId = value;
		}
	}

	private IHeadStyleVoiceOnly_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHeadStyleVoiceOnly 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHeadStyleVoiceOnly_SetValue());
	}

	public static IHeadStyleVoiceOnly Create(Aki.TDConfigMgr.Action.Fb.IHeadStyleVoiceOnly? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHeadStyleVoiceOnly
		{
			FbInstance = instance
		};
	}

	public static IHeadStyleVoiceOnly CreateFromSetValue(IHeadStyleVoiceOnly_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHeadStyleVoiceOnly
		{
			PocoInterface = value
		};
	}

	public new IHeadStyleVoiceOnly_SetValue ToSetValue()
	{
		return new IHeadStyleVoiceOnly_SetValue
		{
			Type = Type,
			WhoId = WhoId
		};
	}
}
