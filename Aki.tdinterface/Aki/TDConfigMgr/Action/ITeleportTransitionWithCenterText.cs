using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeleportTransitionWithCenterText : ITeleportTransitionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithCenterText? FbInstance;

	protected new ITeleportTransitionWithCenterText_SetValue? PocoInterface;

	private PlayFlow _CenterTextFlowCache;

	private bool _CenterTextFlowInited;

	public override ETeleportTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual PlayFlow CenterTextFlow
	{
		get
		{
			if (_CenterTextFlowInited)
			{
				return _CenterTextFlowCache;
			}
			_CenterTextFlowInited = true;
			if (FbInstance != null)
			{
				_CenterTextFlowCache = PlayFlow.Create(FbInstance.CenterTextFlow);
			}
			else
			{
				_CenterTextFlowCache = PocoInterface?.CenterTextFlow;
			}
			return _CenterTextFlowCache;
		}
		set
		{
			GetOrCreatePoco().CenterTextFlow = value;
			_CenterTextFlowInited = false;
		}
	}

	private ITeleportTransitionWithCenterText_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleportTransitionWithCenterText 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleportTransitionWithCenterText_SetValue());
	}

	public static ITeleportTransitionWithCenterText Create(Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithCenterText? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleportTransitionWithCenterText
		{
			FbInstance = instance
		};
	}

	public static ITeleportTransitionWithCenterText CreateFromSetValue(ITeleportTransitionWithCenterText_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleportTransitionWithCenterText
		{
			PocoInterface = value
		};
	}

	public new ITeleportTransitionWithCenterText_SetValue ToSetValue()
	{
		return new ITeleportTransitionWithCenterText_SetValue
		{
			Type = Type,
			CenterTextFlow = CenterTextFlow
		};
	}
}
