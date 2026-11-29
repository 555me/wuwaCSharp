using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAstrologyTextUiConfig : ITextUiConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IAstrologyTextUiConfig? FbInstance;

	protected new IAstrologyTextUiConfig_SetValue? PocoInterface;

	public override ETextUiType Type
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

	public override string? InitTipText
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

	public override string? ProgressTipText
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

	public override string? SkipText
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

	public override string? FinishText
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

	public override List<string>? InitDialogues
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

	public override int? SkipConfirmBoxId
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

	public override string? LoopAudioEvent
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

	private IAstrologyTextUiConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAstrologyTextUiConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAstrologyTextUiConfig_SetValue());
	}

	public static IAstrologyTextUiConfig Create(Aki.TDConfigMgr.Action.Fb.IAstrologyTextUiConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAstrologyTextUiConfig
		{
			FbInstance = instance
		};
	}

	public static IAstrologyTextUiConfig CreateFromSetValue(IAstrologyTextUiConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAstrologyTextUiConfig
		{
			PocoInterface = value
		};
	}

	public new IAstrologyTextUiConfig_SetValue ToSetValue()
	{
		return new IAstrologyTextUiConfig_SetValue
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
