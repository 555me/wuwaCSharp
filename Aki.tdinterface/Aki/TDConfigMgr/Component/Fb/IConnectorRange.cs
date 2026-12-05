using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IConnectorRange : IConnectorLogicType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IConnectorRange Instance;

	private IConnectorEffectConfig? _EffectConfigCache;

	private bool _EffectConfigInited;

	private List<IDynamicEntityMatch>? _MatchConditionsCache;

	private bool _MatchConditionsInited;

	private List<IDynamicEntityMatch>? _KeepConditionsCache;

	private bool _KeepConditionsInited;

	public override EConnectorLogicType Type => (EConnectorLogicType)Instance.Type;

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

	public virtual string ActiveState => Instance.ActiveState;

	public virtual int EnterRange => Instance.EnterRange;

	public virtual int LeaveRange => Instance.LeaveRange;

	public virtual List<IDynamicEntityMatch>? MatchConditions
	{
		get
		{
			if (_MatchConditionsInited)
			{
				return _MatchConditionsCache;
			}
			_MatchConditionsInited = true;
			if ((Instance.NullMask & 1) == 0)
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
			if ((Instance.NullMask & 2) == 0)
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

	public virtual string ConnectedState => Instance.ConnectedState;

	public virtual string DisconnectedState => Instance.DisconnectedState;

	public static IConnectorRange Create(Aki.UniverseEditor.Interface.Fbs.Component.IConnectorRange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IConnectorRange
		{
			Instance = instance.Value
		};
	}
}
