using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonBtOverrideActionInfo : ICommonBtOverrideTaskInfoBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ICommonBtOverrideActionInfo? FbInstance;

	protected new ICommonBtOverrideActionInfo_SetValue? PocoInterface;

	private ActionInfo _ActionCache;

	private bool _ActionInited;

	public override ECommonBtPlaceholderTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECommonBtPlaceholderTargetType.Action;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ActionInfo Action
	{
		get
		{
			if (_ActionInited)
			{
				return _ActionCache;
			}
			_ActionInited = true;
			if (FbInstance != null)
			{
				_ActionCache = ActionInfo.Create(FbInstance.Action);
			}
			else
			{
				_ActionCache = PocoInterface?.Action;
			}
			return _ActionCache;
		}
		set
		{
			GetOrCreatePoco().Action = value;
			_ActionInited = false;
		}
	}

	private ICommonBtOverrideActionInfo_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonBtOverrideActionInfo 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonBtOverrideActionInfo_SetValue());
	}

	public static ICommonBtOverrideActionInfo Create(Aki.TDConfigMgr.Action.Fb.ICommonBtOverrideActionInfo? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonBtOverrideActionInfo
		{
			FbInstance = instance
		};
	}

	public static ICommonBtOverrideActionInfo CreateFromSetValue(ICommonBtOverrideActionInfo_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonBtOverrideActionInfo
		{
			PocoInterface = value
		};
	}

	public new ICommonBtOverrideActionInfo_SetValue ToSetValue()
	{
		return new ICommonBtOverrideActionInfo_SetValue
		{
			Type = Type,
			Action = Action
		};
	}
}
