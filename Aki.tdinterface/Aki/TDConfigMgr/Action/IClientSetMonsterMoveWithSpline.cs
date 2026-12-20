using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientSetMonsterMoveWithSpline : IExecClientBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientSetMonsterMoveWithSpline? FbInstance;

	protected new IClientSetMonsterMoveWithSpline_SetValue? PocoInterface;

	private List<IMonsterMoveSplineConfig> _MoveSplineConfigsCache;

	private bool _MoveSplineConfigsInited;

	public override EExecClientBattleActionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExecClientBattleActionType.SendTagEventToControlCharacter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IMonsterMoveSplineConfig> MoveSplineConfigs
	{
		get
		{
			if (_MoveSplineConfigsInited)
			{
				return _MoveSplineConfigsCache;
			}
			_MoveSplineConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IMonsterMoveSplineConfig> moveSplineConfigs = FbInstance.MoveSplineConfigs;
				if (moveSplineConfigs != null)
				{
					_MoveSplineConfigsCache = new List<IMonsterMoveSplineConfig>(moveSplineConfigs.Count);
					for (int i = 0; i < moveSplineConfigs.Count; i++)
					{
						_MoveSplineConfigsCache.Add(IMonsterMoveSplineConfig.Create(moveSplineConfigs[i]));
					}
				}
			}
			else
			{
				_MoveSplineConfigsCache = PocoInterface?.MoveSplineConfigs;
			}
			return _MoveSplineConfigsCache;
		}
		set
		{
			GetOrCreatePoco().MoveSplineConfigs = value;
			_MoveSplineConfigsInited = false;
		}
	}

	private IClientSetMonsterMoveWithSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IClientSetMonsterMoveWithSpline_SetValue());
	}

	public static IClientSetMonsterMoveWithSpline Create(Aki.TDConfigMgr.Action.Fb.IClientSetMonsterMoveWithSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientSetMonsterMoveWithSpline
		{
			FbInstance = instance
		};
	}

	public static IClientSetMonsterMoveWithSpline CreateFromSetValue(IClientSetMonsterMoveWithSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientSetMonsterMoveWithSpline
		{
			PocoInterface = value
		};
	}

	public new IClientSetMonsterMoveWithSpline_SetValue ToSetValue()
	{
		return new IClientSetMonsterMoveWithSpline_SetValue
		{
			Type = Type,
			MoveSplineConfigs = MoveSplineConfigs
		};
	}
}
