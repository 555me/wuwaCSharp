using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IUniversalTone
{
	protected Aki.TDConfigMgr.Action.Fb.IUniversalTone? FbInstance;

	protected IUniversalTone_SetValue? PocoInterface;

	public virtual int UniversalToneId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UniversalToneId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.UniversalToneId;
		}
		set
		{
			GetOrCreatePoco().UniversalToneId = value;
		}
	}

	public virtual int? TimberId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimberId;
			}
			return PocoInterface?.TimberId;
		}
		set
		{
			GetOrCreatePoco().TimberId = value;
		}
	}

	private IUniversalTone_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUniversalTone 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUniversalTone_SetValue());
	}

	public static IUniversalTone Create(Aki.TDConfigMgr.Action.Fb.IUniversalTone? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUniversalTone
		{
			FbInstance = instance
		};
	}

	public static IUniversalTone CreateFromSetValue(IUniversalTone_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUniversalTone
		{
			PocoInterface = value
		};
	}

	public IUniversalTone_SetValue ToSetValue()
	{
		return new IUniversalTone_SetValue
		{
			UniversalToneId = UniversalToneId,
			TimberId = TimberId
		};
	}
}
