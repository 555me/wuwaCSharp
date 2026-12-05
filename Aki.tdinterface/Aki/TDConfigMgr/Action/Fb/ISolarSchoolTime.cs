using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISolarSchoolTime
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISolarSchoolTime Instance;

	private IVisualNovelDate? _DateCache;

	private bool _DateInited;

	public virtual IVisualNovelDate? Date
	{
		get
		{
			if (_DateInited)
			{
				return _DateCache;
			}
			_DateInited = true;
			_DateCache = IVisualNovelDate.Create(Instance.Date);
			return _DateCache;
		}
	}

	public virtual int PeriodId => Instance.PeriodId;

	public static ISolarSchoolTime Create(Aki.UniverseEditor.Interface.Fbs.Action.ISolarSchoolTime? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISolarSchoolTime
		{
			Instance = instance.Value
		};
	}
}
