using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IOptionLockTip
{
	protected Aki.TDConfigMgr.Action.Fb.IOptionLockTip? FbInstance;

	protected IOptionLockTip_SetValue? PocoInterface;

	public virtual string? TidAppendText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidAppendText;
			}
			return PocoInterface?.TidAppendText;
		}
		set
		{
			GetOrCreatePoco().TidAppendText = value;
		}
	}

	public virtual string? TidHintText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidHintText;
			}
			return PocoInterface?.TidHintText;
		}
		set
		{
			GetOrCreatePoco().TidHintText = value;
		}
	}

	public virtual int? AppendTextId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AppendTextId;
			}
			return PocoInterface?.AppendTextId;
		}
		set
		{
			GetOrCreatePoco().AppendTextId = value;
		}
	}

	public virtual int? HintTextId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HintTextId;
			}
			return PocoInterface?.HintTextId;
		}
		set
		{
			GetOrCreatePoco().HintTextId = value;
		}
	}

	public virtual string? EdTidAppendText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidAppendText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidAppendText = value;
		}
	}

	public virtual string? EdTidHintText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidHintText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidHintText = value;
		}
	}

	private IOptionLockTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOptionLockTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOptionLockTip_SetValue());
	}

	public static IOptionLockTip Create(Aki.TDConfigMgr.Action.Fb.IOptionLockTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOptionLockTip
		{
			FbInstance = instance
		};
	}

	public static IOptionLockTip CreateFromSetValue(IOptionLockTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOptionLockTip
		{
			PocoInterface = value
		};
	}

	public IOptionLockTip_SetValue ToSetValue()
	{
		return new IOptionLockTip_SetValue
		{
			TidAppendText = TidAppendText,
			TidHintText = TidHintText,
			AppendTextId = AppendTextId,
			HintTextId = HintTextId,
			EdTidAppendText = EdTidAppendText,
			EdTidHintText = EdTidHintText
		};
	}
}
