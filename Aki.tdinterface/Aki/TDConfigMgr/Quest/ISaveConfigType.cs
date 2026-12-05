using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISaveConfigType
{
	protected Aki.TDConfigMgr.Quest.Fb.ISaveConfigType? FbInstance;

	protected ISaveConfigType_SetValue? PocoInterface;

	public virtual ESaveConfig Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESaveConfig.SaveNew;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISaveConfigType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISaveConfigType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISaveConfigType_SetValue());
	}

	public static ISaveConfigType Create(Aki.TDConfigMgr.Quest.Fb.ISaveConfigType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISaveConfigType
		{
			FbInstance = instance
		};
	}

	public static ISaveConfigType CreateFromSetValue(ISaveConfigType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISaveConfigType
		{
			PocoInterface = value
		};
	}

	public ISaveConfigType_SetValue ToSetValue()
	{
		return new ISaveConfigType_SetValue
		{
			Type = Type
		};
	}
}
