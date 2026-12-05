using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IWriteLetterConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IWriteLetterConfig? FbInstance;

	protected IWriteLetterConfig_SetValue? PocoInterface;

	public virtual int LetterId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LetterId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LetterId;
		}
		set
		{
			GetOrCreatePoco().LetterId = value;
		}
	}

	private IWriteLetterConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWriteLetterConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWriteLetterConfig_SetValue());
	}

	public static IWriteLetterConfig Create(Aki.TDConfigMgr.Action.Fb.IWriteLetterConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWriteLetterConfig
		{
			FbInstance = instance
		};
	}

	public static IWriteLetterConfig CreateFromSetValue(IWriteLetterConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWriteLetterConfig
		{
			PocoInterface = value
		};
	}

	public IWriteLetterConfig_SetValue ToSetValue()
	{
		return new IWriteLetterConfig_SetValue
		{
			LetterId = LetterId
		};
	}
}
