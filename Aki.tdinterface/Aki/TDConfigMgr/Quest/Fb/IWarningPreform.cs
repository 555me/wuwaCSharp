using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IWarningPreform
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IWarningPreform Instance;

	private Aki.TDConfigMgr.Quest.IWarningPreformType _TypeCache;

	private bool _TypeInited;

	public virtual Aki.TDConfigMgr.Quest.IWarningPreformType Type
	{
		get
		{
			if (_TypeInited)
			{
				return _TypeCache;
			}
			_TypeInited = true;
			_TypeCache = QuestReadHelper.ReadIWarningPreform_Type(Instance);
			return _TypeCache;
		}
	}

	public static IWarningPreform Create(Aki.UniverseEditor.Interface.Fbs.Quest.IWarningPreform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWarningPreform
		{
			Instance = instance.Value
		};
	}
}
