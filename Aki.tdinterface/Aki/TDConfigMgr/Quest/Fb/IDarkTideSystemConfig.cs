using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDarkTideSystemConfig : IEnableSystemConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideSystemConfig Instance;

	private IDarkTideBossEventModule? _ModuleCache;

	private bool _ModuleInited;

	public override EEnableSystemType Type => (EEnableSystemType)Instance.Type;

	public virtual IDarkTideBossEventModule Module
	{
		get
		{
			if (_ModuleInited)
			{
				return _ModuleCache;
			}
			_ModuleInited = true;
			_ModuleCache = IDarkTideBossEventModule.Create(Instance.Module);
			return _ModuleCache;
		}
	}

	public static IDarkTideSystemConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideSystemConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideSystemConfig
		{
			Instance = instance.Value
		};
	}
}
