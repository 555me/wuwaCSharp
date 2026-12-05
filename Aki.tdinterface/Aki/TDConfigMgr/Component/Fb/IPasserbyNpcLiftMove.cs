using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcLiftMove : IPasserbyNpcMoveBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcLiftMove Instance;

	private IPasserbyNpcRideLiftLeaveOnArrivalMove? _NpcLiftConfigCache;

	private bool _NpcLiftConfigInited;

	public override EPasserbyNpcMoveType Type => (EPasserbyNpcMoveType)Instance.Type;

	public virtual IPasserbyNpcRideLiftLeaveOnArrivalMove NpcLiftConfig
	{
		get
		{
			if (_NpcLiftConfigInited)
			{
				return _NpcLiftConfigCache;
			}
			_NpcLiftConfigInited = true;
			_NpcLiftConfigCache = IPasserbyNpcRideLiftLeaveOnArrivalMove.Create(Instance.NpcLiftConfig);
			return _NpcLiftConfigCache;
		}
	}

	public static IPasserbyNpcLiftMove Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcLiftMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcLiftMove
		{
			Instance = instance.Value
		};
	}
}
