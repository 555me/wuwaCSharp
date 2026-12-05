using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ResetEntity : ActionParams
{
	private IResetEntity Instance;

	private Aki.TDConfigMgr.Action.IResetEntityConfig _ResetEntityConfigCache;

	private bool _ResetEntityConfigInited;

	public virtual Aki.TDConfigMgr.Action.IResetEntityConfig ResetEntityConfig
	{
		get
		{
			if (_ResetEntityConfigInited)
			{
				return _ResetEntityConfigCache;
			}
			_ResetEntityConfigInited = true;
			_ResetEntityConfigCache = ActionReadHelper.ReadResetEntity_ResetEntityConfig(Instance);
			return _ResetEntityConfigCache;
		}
	}

	public static ResetEntity Create(IResetEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ResetEntity
		{
			Instance = instance.Value
		};
	}
}
