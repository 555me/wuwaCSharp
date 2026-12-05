using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TCsvTeleportTransitionData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.TCsvTeleportTransitionData Instance;

	private Aki.TDConfigMgr.Action.ITeleportTransitionType _DataCache;

	private bool _DataInited;

	public virtual int Id => Instance.Id;

	public virtual Aki.TDConfigMgr.Action.ITeleportTransitionType Data
	{
		get
		{
			if (_DataInited)
			{
				return _DataCache;
			}
			_DataInited = true;
			_DataCache = ActionReadHelper.ReadTCsvTeleportTransitionData_Data(Instance);
			return _DataCache;
		}
	}

	public static TCsvTeleportTransitionData Create(Aki.UniverseEditor.Interface.Fbs.Action.TCsvTeleportTransitionData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TCsvTeleportTransitionData
		{
			Instance = instance.Value
		};
	}
}
