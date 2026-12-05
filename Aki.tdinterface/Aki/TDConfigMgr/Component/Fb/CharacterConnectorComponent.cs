using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class CharacterConnectorComponent : IComponentBase
{
	private ICharacterConnectorComponent Instance;

	private ICharacterConnectorRange? _LogicTypeCache;

	private bool _LogicTypeInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual ICharacterConnectorRange LogicType
	{
		get
		{
			if (_LogicTypeInited)
			{
				return _LogicTypeCache;
			}
			_LogicTypeInited = true;
			_LogicTypeCache = ICharacterConnectorRange.Create(Instance.LogicType);
			return _LogicTypeCache;
		}
	}

	public static CharacterConnectorComponent Create(ICharacterConnectorComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new CharacterConnectorComponent
		{
			Instance = instance.Value
		};
	}
}
