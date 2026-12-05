using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICharacterConnectorLogicType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICharacterConnectorLogicType Instance;

	private IConnectorEffectConfig? _EffectConfigCache;

	private bool _EffectConfigInited;

	public virtual ECharacterConnectorLogicType Type => (ECharacterConnectorLogicType)Instance.Type;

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

	public static ICharacterConnectorLogicType Create(Aki.UniverseEditor.Interface.Fbs.Component.ICharacterConnectorLogicType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICharacterConnectorLogicType
		{
			Instance = instance.Value
		};
	}
}
