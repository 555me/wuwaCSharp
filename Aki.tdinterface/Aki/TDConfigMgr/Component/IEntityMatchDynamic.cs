using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityMatchDynamic : IEntityMatchConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IEntityMatchDynamic? FbInstance;

	protected new IEntityMatchDynamic_SetValue? PocoInterface;

	private List<IDynamicEntityMatch> _MatchEntityCache;

	private bool _MatchEntityInited;

	public override EEntityMatchType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEntityMatchType.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IDynamicEntityMatch> MatchEntity
	{
		get
		{
			if (_MatchEntityInited)
			{
				return _MatchEntityCache;
			}
			_MatchEntityInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IDynamicEntityMatch> matchEntity = FbInstance.MatchEntity;
				if (matchEntity != null)
				{
					_MatchEntityCache = new List<IDynamicEntityMatch>(matchEntity.Count);
					for (int i = 0; i < matchEntity.Count; i++)
					{
						_MatchEntityCache.Add(IDynamicEntityMatch.Create(matchEntity[i]));
					}
				}
			}
			else
			{
				_MatchEntityCache = PocoInterface?.MatchEntity;
			}
			return _MatchEntityCache;
		}
		set
		{
			GetOrCreatePoco().MatchEntity = value;
			_MatchEntityInited = false;
		}
	}

	private IEntityMatchDynamic_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityMatchDynamic 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityMatchDynamic_SetValue());
	}

	public static IEntityMatchDynamic Create(Aki.TDConfigMgr.Component.Fb.IEntityMatchDynamic? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityMatchDynamic
		{
			FbInstance = instance
		};
	}

	public static IEntityMatchDynamic CreateFromSetValue(IEntityMatchDynamic_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityMatchDynamic
		{
			PocoInterface = value
		};
	}

	public new IEntityMatchDynamic_SetValue ToSetValue()
	{
		return new IEntityMatchDynamic_SetValue
		{
			Type = Type,
			MatchEntity = MatchEntity
		};
	}
}
