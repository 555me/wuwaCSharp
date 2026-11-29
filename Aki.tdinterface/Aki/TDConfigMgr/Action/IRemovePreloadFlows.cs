using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRemovePreloadFlows : IRemovePreloadResourceCharacterType
{
	protected new Aki.TDConfigMgr.Action.Fb.IRemovePreloadFlows? FbInstance;

	protected new IRemovePreloadFlows_SetValue? PocoInterface;

	private PlayFlow _FlowIdCache;

	private bool _FlowIdInited;

	public override ERemovePreloadResourceObjectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual PlayFlow FlowId
	{
		get
		{
			if (_FlowIdInited)
			{
				return _FlowIdCache;
			}
			_FlowIdInited = true;
			if (FbInstance != null)
			{
				_FlowIdCache = PlayFlow.Create(FbInstance.FlowId);
			}
			else
			{
				_FlowIdCache = PocoInterface?.FlowId;
			}
			return _FlowIdCache;
		}
		set
		{
			GetOrCreatePoco().FlowId = value;
			_FlowIdInited = false;
		}
	}

	private IRemovePreloadFlows_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRemovePreloadFlows 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRemovePreloadFlows_SetValue());
	}

	public static IRemovePreloadFlows Create(Aki.TDConfigMgr.Action.Fb.IRemovePreloadFlows? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRemovePreloadFlows
		{
			FbInstance = instance
		};
	}

	public static IRemovePreloadFlows CreateFromSetValue(IRemovePreloadFlows_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRemovePreloadFlows
		{
			PocoInterface = value
		};
	}

	public new IRemovePreloadFlows_SetValue ToSetValue()
	{
		return new IRemovePreloadFlows_SetValue
		{
			Type = Type,
			FlowId = FlowId
		};
	}
}
