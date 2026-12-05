using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISubScreenCustomInitData : ISubScreenInitData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISubScreenCustomInitData Instance;

	private ISubScreenConfig? _InitConfigCache;

	private bool _InitConfigInited;

	public override ESubScreenInitDataType Type => (ESubScreenInitDataType)Instance.Type;

	public override string SubScreenKey => Instance.SubScreenKey;

	public virtual ISubScreenConfig InitConfig
	{
		get
		{
			if (_InitConfigInited)
			{
				return _InitConfigCache;
			}
			_InitConfigInited = true;
			_InitConfigCache = ISubScreenConfig.Create(Instance.InitConfig);
			return _InitConfigCache;
		}
	}

	public static ISubScreenCustomInitData Create(Aki.UniverseEditor.Interface.Fbs.Action.ISubScreenCustomInitData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISubScreenCustomInitData
		{
			Instance = instance.Value
		};
	}
}
