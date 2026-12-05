using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IConnectorLogicType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IConnectorLogicType Instance;

	private IConnectorEffectConfig? _EffectConfigCache;

	private bool _EffectConfigInited;

	public virtual EConnectorLogicType Type => (EConnectorLogicType)Instance.Type;

	public virtual IConnectorEffectConfig EffectConfig
	{
		get
		{
			if (_EffectConfigInited)
			{
				return _EffectConfigCache;
			}
			_EffectConfigInited = true;
			_EffectConfigCache = IConnectorEffectConfig.Create(Instance.EffectConfig);
			return _EffectConfigCache;
		}
	}

	public static IConnectorLogicType Create(Aki.UniverseEditor.Interface.Fbs.Component.IConnectorLogicType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IConnectorLogicType
		{
			Instance = instance.Value
		};
	}
}
