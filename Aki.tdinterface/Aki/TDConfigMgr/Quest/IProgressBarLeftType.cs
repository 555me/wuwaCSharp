using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IProgressBarLeftType
{
	protected Aki.TDConfigMgr.Quest.Fb.IProgressBarLeftType? FbInstance;

	protected IProgressBarLeftType_SetValue? PocoInterface;

	public virtual EProgressBarLeftType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EProgressBarLeftType.UseCount;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IProgressBarLeftType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IProgressBarLeftType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IProgressBarLeftType_SetValue());
	}

	public static IProgressBarLeftType Create(Aki.TDConfigMgr.Quest.Fb.IProgressBarLeftType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IProgressBarLeftType
		{
			FbInstance = instance
		};
	}

	public static IProgressBarLeftType CreateFromSetValue(IProgressBarLeftType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IProgressBarLeftType
		{
			PocoInterface = value
		};
	}

	public IProgressBarLeftType_SetValue ToSetValue()
	{
		return new IProgressBarLeftType_SetValue
		{
			Type = Type
		};
	}
}
