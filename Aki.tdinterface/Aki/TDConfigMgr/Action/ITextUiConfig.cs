using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITextUiConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ITextUiConfig? FbInstance;

	protected ITextUiConfig_SetValue? PocoInterface;

	public virtual ETextUiType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETextUiType.Astrology;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string? InitTipText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitTipText;
			}
			return PocoInterface?.InitTipText;
		}
		set
		{
			GetOrCreatePoco().InitTipText = value;
		}
	}

	public virtual string? ProgressTipText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ProgressTipText;
			}
			return PocoInterface?.ProgressTipText;
		}
		set
		{
			GetOrCreatePoco().ProgressTipText = value;
		}
	}

	public virtual string? SkipText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkipText;
			}
			return PocoInterface?.SkipText;
		}
		set
		{
			GetOrCreatePoco().SkipText = value;
		}
	}

	public virtual string? FinishText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FinishText;
			}
			return PocoInterface?.FinishText;
		}
		set
		{
			GetOrCreatePoco().FinishText = value;
		}
	}

	public virtual List<string>? InitDialogues
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitDialogues;
			}
			return PocoInterface?.InitDialogues;
		}
		set
		{
			GetOrCreatePoco().InitDialogues = value;
		}
	}

	public virtual int? SkipConfirmBoxId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkipConfirmBoxId;
			}
			return PocoInterface?.SkipConfirmBoxId;
		}
		set
		{
			GetOrCreatePoco().SkipConfirmBoxId = value;
		}
	}

	public virtual string? LoopAudioEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LoopAudioEvent;
			}
			return PocoInterface?.LoopAudioEvent;
		}
		set
		{
			GetOrCreatePoco().LoopAudioEvent = value;
		}
	}

	private ITextUiConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITextUiConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITextUiConfig_SetValue());
	}

	public static ITextUiConfig Create(Aki.TDConfigMgr.Action.Fb.ITextUiConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITextUiConfig
		{
			FbInstance = instance
		};
	}

	public static ITextUiConfig CreateFromSetValue(ITextUiConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITextUiConfig
		{
			PocoInterface = value
		};
	}

	public ITextUiConfig_SetValue ToSetValue()
	{
		return new ITextUiConfig_SetValue
		{
			Type = Type,
			InitTipText = InitTipText,
			ProgressTipText = ProgressTipText,
			SkipText = SkipText,
			FinishText = FinishText,
			InitDialogues = InitDialogues,
			SkipConfirmBoxId = SkipConfirmBoxId,
			LoopAudioEvent = LoopAudioEvent
		};
	}
}
