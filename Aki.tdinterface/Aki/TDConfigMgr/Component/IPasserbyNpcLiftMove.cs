using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcLiftMove : IPasserbyNpcMoveBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IPasserbyNpcLiftMove? FbInstance;

	protected new IPasserbyNpcLiftMove_SetValue? PocoInterface;

	private IPasserbyNpcRideLiftLeaveOnArrivalMove _NpcLiftConfigCache;

	private bool _NpcLiftConfigInited;

	public override EPasserbyNpcMoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPasserbyNpcMoveType.Spline;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IPasserbyNpcRideLiftLeaveOnArrivalMove NpcLiftConfig
	{
		get
		{
			if (_NpcLiftConfigInited)
			{
				return _NpcLiftConfigCache;
			}
			_NpcLiftConfigInited = true;
			if (FbInstance != null)
			{
				_NpcLiftConfigCache = IPasserbyNpcRideLiftLeaveOnArrivalMove.Create(FbInstance.NpcLiftConfig);
			}
			else
			{
				_NpcLiftConfigCache = PocoInterface?.NpcLiftConfig;
			}
			return _NpcLiftConfigCache;
		}
		set
		{
			GetOrCreatePoco().NpcLiftConfig = value;
			_NpcLiftConfigInited = false;
		}
	}

	private IPasserbyNpcLiftMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcLiftMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcLiftMove_SetValue());
	}

	public static IPasserbyNpcLiftMove Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcLiftMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcLiftMove
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcLiftMove CreateFromSetValue(IPasserbyNpcLiftMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcLiftMove
		{
			PocoInterface = value
		};
	}

	public new IPasserbyNpcLiftMove_SetValue ToSetValue()
	{
		return new IPasserbyNpcLiftMove_SetValue
		{
			Type = Type,
			NpcLiftConfig = NpcLiftConfig
		};
	}
}
