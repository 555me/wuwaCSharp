using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IEaseDataConverter))]
public class IEaseData
{
	protected Aki.TDConfigMgr.Action.Fb.IEaseData? FbInstance;

	protected IEaseData_SetValue? PocoInterface;

	public virtual EEaseType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEaseType.Linear;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	private IEaseData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEaseData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEaseData_SetValue());
	}

	public static IEaseData Create(Aki.TDConfigMgr.Action.Fb.IEaseData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEaseData
		{
			FbInstance = instance
		};
	}

	public static IEaseData CreateFromSetValue(IEaseData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEaseData
		{
			PocoInterface = value
		};
	}

	public IEaseData_SetValue ToSetValue()
	{
		return new IEaseData_SetValue
		{
			Type = Type,
			Duration = Duration
		};
	}
}
