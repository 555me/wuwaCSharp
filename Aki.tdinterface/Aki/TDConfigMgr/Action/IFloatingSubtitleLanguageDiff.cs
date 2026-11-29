using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFloatingSubtitleLanguageDiff : IPreprocessOperationConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IFloatingSubtitleLanguageDiff? FbInstance;

	protected new IFloatingSubtitleLanguageDiff_SetValue? PocoInterface;

	public override EPreprocessOperation Type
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

	private IFloatingSubtitleLanguageDiff_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFloatingSubtitleLanguageDiff 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFloatingSubtitleLanguageDiff_SetValue());
	}

	public static IFloatingSubtitleLanguageDiff Create(Aki.TDConfigMgr.Action.Fb.IFloatingSubtitleLanguageDiff? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFloatingSubtitleLanguageDiff
		{
			FbInstance = instance
		};
	}

	public static IFloatingSubtitleLanguageDiff CreateFromSetValue(IFloatingSubtitleLanguageDiff_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFloatingSubtitleLanguageDiff
		{
			PocoInterface = value
		};
	}

	public new IFloatingSubtitleLanguageDiff_SetValue ToSetValue()
	{
		return new IFloatingSubtitleLanguageDiff_SetValue
		{
			Type = Type
		};
	}
}
