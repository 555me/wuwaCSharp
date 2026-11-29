using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPhoneRecordActionConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IPhoneRecordActionConfig? FbInstance;

	protected IPhoneRecordActionConfig_SetValue? PocoInterface;

	public virtual int? PhoneMessageId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PhoneMessageId;
			}
			return PocoInterface?.PhoneMessageId;
		}
		set
		{
			GetOrCreatePoco().PhoneMessageId = value;
		}
	}

	public virtual int? DialogProgress
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DialogProgress;
			}
			return PocoInterface?.DialogProgress;
		}
		set
		{
			GetOrCreatePoco().DialogProgress = value;
		}
	}

	private IPhoneRecordActionConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPhoneRecordActionConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPhoneRecordActionConfig_SetValue());
	}

	public static IPhoneRecordActionConfig Create(Aki.TDConfigMgr.Action.Fb.IPhoneRecordActionConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPhoneRecordActionConfig
		{
			FbInstance = instance
		};
	}

	public static IPhoneRecordActionConfig CreateFromSetValue(IPhoneRecordActionConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPhoneRecordActionConfig
		{
			PocoInterface = value
		};
	}

	public IPhoneRecordActionConfig_SetValue ToSetValue()
	{
		return new IPhoneRecordActionConfig_SetValue
		{
			PhoneMessageId = PhoneMessageId,
			DialogProgress = DialogProgress
		};
	}
}
