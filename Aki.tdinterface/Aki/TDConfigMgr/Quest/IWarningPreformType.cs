using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IWarningPreformType
{
	protected Aki.TDConfigMgr.Quest.Fb.IWarningPreformType? FbInstance;

	protected IWarningPreformType_SetValue? PocoInterface;

	public virtual EWarningPreformType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWarningPreformType.FadeInScreen;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IWarningPreformType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWarningPreformType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWarningPreformType_SetValue());
	}

	public static IWarningPreformType Create(Aki.TDConfigMgr.Quest.Fb.IWarningPreformType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWarningPreformType
		{
			FbInstance = instance
		};
	}

	public static IWarningPreformType CreateFromSetValue(IWarningPreformType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWarningPreformType
		{
			PocoInterface = value
		};
	}

	public IWarningPreformType_SetValue ToSetValue()
	{
		return new IWarningPreformType_SetValue
		{
			Type = Type
		};
	}
}
