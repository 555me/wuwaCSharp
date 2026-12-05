using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICharacterConnectorRange : ICharacterConnectorLogicType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICharacterConnectorRange Instance;

	private IConnectorEffectConfig? _EffectConfigCache;

	private bool _EffectConfigInited;

	private List<int>? _TagConditionsCache;

	private bool _TagConditionsInited;

	private List<IDynamicEntityMatch>? _MatchConditionsCache;

	private bool _MatchConditionsInited;

	private List<IDynamicEntityMatch>? _KeepConditionsCache;

	private bool _KeepConditionsInited;

	public override ECharacterConnectorLogicType Type => (ECharacterConnectorLogicType)Instance.Type;

	public override IConnectorEffectConfig EffectConfig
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

	public virtual int EnterRange => Instance.EnterRange;

	public virtual int LeaveRange => Instance.LeaveRange;

	public virtual List<int>? TagConditions
	{
		get
		{
			if (_TagConditionsInited)
			{
				return _TagConditionsCache;
			}
			_TagConditionsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int tagConditionsLength = Instance.TagConditionsLength;
			_TagConditionsCache = new List<int>(tagConditionsLength);
			for (int i = 0; i < tagConditionsLength; i++)
			{
				_TagConditionsCache.Add(Instance.TagConditions(i));
			}
			return _TagConditionsCache;
		}
	}

	public virtual List<IDynamicEntityMatch>? MatchConditions
	{
		get
		{
			if (_MatchConditionsInited)
			{
				return _MatchConditionsCache;
			}
			_MatchConditionsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int matchConditionsLength = Instance.MatchConditionsLength;
			_MatchConditionsCache = new List<IDynamicEntityMatch>(matchConditionsLength);
			for (int i = 0; i < matchConditionsLength; i++)
			{
				_MatchConditionsCache.Add(IDynamicEntityMatch.Create(Instance.MatchConditions(i)));
			}
			return _MatchConditionsCache;
		}
	}

	public virtual List<IDynamicEntityMatch>? KeepConditions
	{
		get
		{
			if (_KeepConditionsInited)
			{
				return _KeepConditionsCache;
			}
			_KeepConditionsInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int keepConditionsLength = Instance.KeepConditionsLength;
			_KeepConditionsCache = new List<IDynamicEntityMatch>(keepConditionsLength);
			for (int i = 0; i < keepConditionsLength; i++)
			{
				_KeepConditionsCache.Add(IDynamicEntityMatch.Create(Instance.KeepConditions(i)));
			}
			return _KeepConditionsCache;
		}
	}

	public static ICharacterConnectorRange Create(Aki.UniverseEditor.Interface.Fbs.Component.ICharacterConnectorRange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICharacterConnectorRange
		{
			Instance = instance.Value
		};
	}
}
