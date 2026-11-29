using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAstrologyTextUiConfig : ITextUiConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAstrologyTextUiConfig Instance;

	private List<string>? _InitDialoguesCache;

	private bool _InitDialoguesInited;

	public override ETextUiType Type => (ETextUiType)Instance.Type;

	public override string? InitTipText => Instance.InitTipText;

	public override string? ProgressTipText => Instance.ProgressTipText;

	public override string? SkipText => Instance.SkipText;

	public override string? FinishText => Instance.FinishText;

	public override List<string>? InitDialogues
	{
		get
		{
			if (_InitDialoguesInited)
			{
				return _InitDialoguesCache;
			}
			_InitDialoguesInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int initDialoguesLength = Instance.InitDialoguesLength;
			_InitDialoguesCache = new List<string>(initDialoguesLength);
			for (int i = 0; i < initDialoguesLength; i++)
			{
				_InitDialoguesCache.Add(Instance.InitDialogues(i));
			}
			return _InitDialoguesCache;
		}
	}

	public override int? SkipConfirmBoxId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.SkipConfirmBoxId;
		}
	}

	public override string? LoopAudioEvent => Instance.LoopAudioEvent;

	public static IAstrologyTextUiConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IAstrologyTextUiConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAstrologyTextUiConfig
		{
			Instance = instance.Value
		};
	}
}
