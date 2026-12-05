using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITextUiConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITextUiConfig Instance;

	private List<string>? _InitDialoguesCache;

	private bool _InitDialoguesInited;

	public virtual ETextUiType Type => (ETextUiType)Instance.Type;

	public virtual string? InitTipText => Instance.InitTipText;

	public virtual string? ProgressTipText => Instance.ProgressTipText;

	public virtual string? SkipText => Instance.SkipText;

	public virtual string? FinishText => Instance.FinishText;

	public virtual List<string>? InitDialogues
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

	public virtual int? SkipConfirmBoxId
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

	public virtual string? LoopAudioEvent => Instance.LoopAudioEvent;

	public static ITextUiConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ITextUiConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITextUiConfig
		{
			Instance = instance.Value
		};
	}
}
