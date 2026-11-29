using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ConnectorComponent : IComponentBase
{
	private IConnectorComponent Instance;

	private Aki.TDConfigMgr.Component.IConnectorLogicType _LogicTypeCache;

	private bool _LogicTypeInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual Aki.TDConfigMgr.Component.IConnectorLogicType LogicType
	{
		get
		{
			if (_LogicTypeInited)
			{
				return _LogicTypeCache;
			}
			_LogicTypeInited = true;
			_LogicTypeCache = ComponentReadHelper.ReadConnectorComponent_LogicType(Instance);
			return _LogicTypeCache;
		}
	}

	public static ConnectorComponent Create(IConnectorComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ConnectorComponent
		{
			Instance = instance.Value
		};
	}
}
