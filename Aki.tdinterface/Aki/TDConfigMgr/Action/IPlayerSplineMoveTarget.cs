using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayerSplineMoveTarget : ISplineMoveTargetType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayerSplineMoveTarget? FbInstance;

	protected new IPlayerSplineMoveTarget_SetValue? PocoInterface;

	private IThreeStageSplineMoveMontage _CustomMoveMontageCache;

	private bool _CustomMoveMontageInited;

	public override ESplineMoveTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESplineMoveTargetType.Entity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IThreeStageSplineMoveMontage? CustomMoveMontage
	{
		get
		{
			if (_CustomMoveMontageInited)
			{
				return _CustomMoveMontageCache;
			}
			_CustomMoveMontageInited = true;
			if (FbInstance != null)
			{
				_CustomMoveMontageCache = IThreeStageSplineMoveMontage.Create(FbInstance.CustomMoveMontage);
			}
			else
			{
				_CustomMoveMontageCache = PocoInterface?.CustomMoveMontage;
			}
			return _CustomMoveMontageCache;
		}
		set
		{
			GetOrCreatePoco().CustomMoveMontage = value;
			_CustomMoveMontageInited = false;
		}
	}

	private IPlayerSplineMoveTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayerSplineMoveTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayerSplineMoveTarget_SetValue());
	}

	public static IPlayerSplineMoveTarget Create(Aki.TDConfigMgr.Action.Fb.IPlayerSplineMoveTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayerSplineMoveTarget
		{
			FbInstance = instance
		};
	}

	public static IPlayerSplineMoveTarget CreateFromSetValue(IPlayerSplineMoveTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayerSplineMoveTarget
		{
			PocoInterface = value
		};
	}

	public new IPlayerSplineMoveTarget_SetValue ToSetValue()
	{
		return new IPlayerSplineMoveTarget_SetValue
		{
			Type = Type,
			CustomMoveMontage = CustomMoveMontage
		};
	}
}
