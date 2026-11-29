using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IProgressBar
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IProgressBar Instance;

	private IProgressCalculate? _ProgressCalculateCache;

	private bool _ProgressCalculateInited;

	public virtual EProgressBarStyle ProgressStyle => (EProgressBarStyle)Instance.ProgressStyle;

	public virtual IProgressCalculate ProgressCalculate
	{
		get
		{
			if (_ProgressCalculateInited)
			{
				return _ProgressCalculateCache;
			}
			_ProgressCalculateInited = true;
			_ProgressCalculateCache = IProgressCalculate.Create(Instance.ProgressCalculate);
			return _ProgressCalculateCache;
		}
	}

	public static IProgressBar Create(Aki.UniverseEditor.Interface.Fbs.Quest.IProgressBar? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IProgressBar
		{
			Instance = instance.Value
		};
	}
}
