using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetMonsterMoveWithSpline : IExecBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetMonsterMoveWithSpline? FbInstance;

	protected new ISetMonsterMoveWithSpline_SetValue? PocoInterface;

	private List<IMonsterMoveSplineConfig> _MoveSplineConfigsCache;

	private bool _MoveSplineConfigsInited;

	public override EExecBattleActionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExecBattleActionType.SetBattleTags;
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

	private ISetMonsterMoveWithSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetMonsterMoveWithSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetMonsterMoveWithSpline_SetValue());
	}

	public static ISetMonsterMoveWithSpline Create(Aki.TDConfigMgr.Action.Fb.ISetMonsterMoveWithSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetMonsterMoveWithSpline
		{
			FbInstance = instance
		};
	}

	public static ISetMonsterMoveWithSpline CreateFromSetValue(ISetMonsterMoveWithSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetMonsterMoveWithSpline
		{
			PocoInterface = value
		};
	}

	public new ISetMonsterMoveWithSpline_SetValue ToSetValue()
	{
		return new ISetMonsterMoveWithSpline_SetValue
		{
			Type = Type,
			MoveSplineConfigs = MoveSplineConfigs
		};
	}
}
