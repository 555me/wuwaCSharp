using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPreloadFlows : IPreloadCharacterType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPreloadFlows? FbInstance;

	protected new IPreloadFlows_SetValue? PocoInterface;

	private PlayFlow _FlowDataCache;

	private bool _FlowDataInited;

	public override EPreloadObjectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPreloadObjectType.PreloadTrialCharacterForSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual PlayFlow FlowData
	{
		get
		{
			if (_FlowDataInited)
			{
				return _FlowDataCache;
			}
			_FlowDataInited = true;
			if (FbInstance != null)
			{
				_FlowDataCache = PlayFlow.Create(FbInstance.FlowData);
			}
			else
			{
				_FlowDataCache = PocoInterface?.FlowData;
			}
			return _FlowDataCache;
		}
		set
		{
			GetOrCreatePoco().FlowData = value;
			_FlowDataInited = false;
		}
	}

	private IPreloadFlows_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPreloadFlows 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPreloadFlows_SetValue());
	}

	public static IPreloadFlows Create(Aki.TDConfigMgr.Action.Fb.IPreloadFlows? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPreloadFlows
		{
			FbInstance = instance
		};
	}

	public static IPreloadFlows CreateFromSetValue(IPreloadFlows_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPreloadFlows
		{
			PocoInterface = value
		};
	}

	public new IPreloadFlows_SetValue ToSetValue()
	{
		return new IPreloadFlows_SetValue
		{
			Type = Type,
			FlowData = FlowData
		};
	}
}
