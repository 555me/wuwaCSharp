using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class CustomJson : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.CustomJson? FbInstance;

	protected CustomJson_SetValue? PocoInterface;

	public virtual string Name
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Name;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Name;
		}
		set
		{
			GetOrCreatePoco().Name = value;
		}
	}

	public virtual string JsonString
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.JsonString;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.JsonString;
		}
		set
		{
			GetOrCreatePoco().JsonString = value;
		}
	}

	private CustomJson_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("CustomJson 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new CustomJson_SetValue());
	}

	public static CustomJson Create(Aki.TDConfigMgr.Action.Fb.CustomJson? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new CustomJson
		{
			FbInstance = instance
		};
	}

	public static CustomJson CreateFromSetValue(CustomJson_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new CustomJson
		{
			PocoInterface = value
		};
	}

	public CustomJson_SetValue ToSetValue()
	{
		return new CustomJson_SetValue
		{
			Name = Name,
			JsonString = JsonString
		};
	}
}
