using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPreprocessOperationConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IPreprocessOperationConfig? FbInstance;

	protected IPreprocessOperationConfig_SetValue? PocoInterface;

	public virtual EPreprocessOperation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPreprocessOperation.FloatingSubtitleLanguageDiff;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPreprocessOperationConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPreprocessOperationConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPreprocessOperationConfig_SetValue());
	}

	public static IPreprocessOperationConfig Create(Aki.TDConfigMgr.Action.Fb.IPreprocessOperationConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPreprocessOperationConfig
		{
			FbInstance = instance
		};
	}

	public static IPreprocessOperationConfig CreateFromSetValue(IPreprocessOperationConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPreprocessOperationConfig
		{
			PocoInterface = value
		};
	}

	public IPreprocessOperationConfig_SetValue ToSetValue()
	{
		return new IPreprocessOperationConfig_SetValue
		{
			Type = Type
		};
	}
}
