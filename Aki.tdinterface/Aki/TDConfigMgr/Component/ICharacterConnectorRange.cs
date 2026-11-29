using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICharacterConnectorRange : ICharacterConnectorLogicType
{
	protected new Aki.TDConfigMgr.Component.Fb.ICharacterConnectorRange? FbInstance;

	protected new ICharacterConnectorRange_SetValue? PocoInterface;

	private IConnectorEffectConfig _EffectConfigCache;

	private bool _EffectConfigInited;

	private List<IDynamicEntityMatch>? _MatchConditionsCache;

	private bool _MatchConditionsInited;

	private List<IDynamicEntityMatch>? _KeepConditionsCache;

	private bool _KeepConditionsInited;

	public override ECharacterConnectorLogicType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECharacterConnectorLogicType.Range;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override IConnectorEffectConfig EffectConfig
	{
		get
		{
			if (_EffectConfigInited)
			{
				return _EffectConfigCache;
			}
			_EffectConfigInited = true;
			if (FbInstance != null)
			{
				_EffectConfigCache = IConnectorEffectConfig.Create(FbInstance.EffectConfig);
			}
			else
			{
				_EffectConfigCache = PocoInterface?.EffectConfig;
			}
			return _EffectConfigCache;
		}
		set
		{
			GetOrCreatePoco().EffectConfig = value;
			_EffectConfigInited = false;
		}
	}

	public virtual int EnterRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnterRange;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EnterRange;
		}
		set
		{
			GetOrCreatePoco().EnterRange = value;
		}
	}

	public virtual int LeaveRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LeaveRange;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LeaveRange;
		}
		set
		{
			GetOrCreatePoco().LeaveRange = value;
		}
	}

	public virtual List<int>? TagConditions
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TagConditions;
			}
			return PocoInterface?.TagConditions;
		}
		set
		{
			GetOrCreatePoco().TagConditions = value;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IDynamicEntityMatch> matchConditions = FbInstance.MatchConditions;
				if (matchConditions != null)
				{
					_MatchConditionsCache = new List<IDynamicEntityMatch>(matchConditions.Count);
					for (int i = 0; i < matchConditions.Count; i++)
					{
						_MatchConditionsCache.Add(IDynamicEntityMatch.Create(matchConditions[i]));
					}
				}
			}
			else
			{
				_MatchConditionsCache = PocoInterface?.MatchConditions;
			}
			return _MatchConditionsCache;
		}
		set
		{
			GetOrCreatePoco().MatchConditions = value;
			_MatchConditionsInited = false;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IDynamicEntityMatch> keepConditions = FbInstance.KeepConditions;
				if (keepConditions != null)
				{
					_KeepConditionsCache = new List<IDynamicEntityMatch>(keepConditions.Count);
					for (int i = 0; i < keepConditions.Count; i++)
					{
						_KeepConditionsCache.Add(IDynamicEntityMatch.Create(keepConditions[i]));
					}
				}
			}
			else
			{
				_KeepConditionsCache = PocoInterface?.KeepConditions;
			}
			return _KeepConditionsCache;
		}
		set
		{
			GetOrCreatePoco().KeepConditions = value;
			_KeepConditionsInited = false;
		}
	}

	private ICharacterConnectorRange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICharacterConnectorRange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICharacterConnectorRange_SetValue());
	}

	public static ICharacterConnectorRange Create(Aki.TDConfigMgr.Component.Fb.ICharacterConnectorRange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICharacterConnectorRange
		{
			FbInstance = instance
		};
	}

	public static ICharacterConnectorRange CreateFromSetValue(ICharacterConnectorRange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICharacterConnectorRange
		{
			PocoInterface = value
		};
	}

	public new ICharacterConnectorRange_SetValue ToSetValue()
	{
		return new ICharacterConnectorRange_SetValue
		{
			Type = Type,
			EffectConfig = EffectConfig,
			EnterRange = EnterRange,
			LeaveRange = LeaveRange,
			TagConditions = TagConditions,
			MatchConditions = MatchConditions,
			KeepConditions = KeepConditions
		};
	}
}
