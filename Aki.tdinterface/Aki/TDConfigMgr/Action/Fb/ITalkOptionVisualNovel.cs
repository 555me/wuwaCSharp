using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOptionVisualNovel : ITalkOptionParamType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionVisualNovel Instance;

	private List<Aki.TDConfigMgr.Action.IVisualNovelPerformanceBase>? _OptionPerformancesCache;

	private bool _OptionPerformancesInited;

	private ITalkOptionVisualNovelDoubleConfirm? _DoubleConfirmCache;

	private bool _DoubleConfirmInited;

	public override ETalkOptionParamType Type => (ETalkOptionParamType)Instance.Type;

	public virtual int? PlotOptionId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.PlotOptionId;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.IVisualNovelPerformanceBase>? OptionPerformances
	{
		get
		{
			if (_OptionPerformancesInited)
			{
				return _OptionPerformancesCache;
			}
			_OptionPerformancesInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			_OptionPerformancesCache = ActionReadHelper.ReadITalkOptionVisualNovel_OptionPerformances(Instance);
			return _OptionPerformancesCache;
		}
	}

	public virtual ITalkOptionVisualNovelDoubleConfirm? DoubleConfirm
	{
		get
		{
			if (_DoubleConfirmInited)
			{
				return _DoubleConfirmCache;
			}
			_DoubleConfirmInited = true;
			_DoubleConfirmCache = ITalkOptionVisualNovelDoubleConfirm.Create(Instance.DoubleConfirm);
			return _DoubleConfirmCache;
		}
	}

	public static ITalkOptionVisualNovel Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionVisualNovel? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOptionVisualNovel
		{
			Instance = instance.Value
		};
	}
}
