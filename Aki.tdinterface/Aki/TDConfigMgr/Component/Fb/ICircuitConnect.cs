using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICircuitConnect : ITurntableConnectorGameplayBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnect Instance;

	private ICircuitConnectLevelData? _LevelDataCache;

	private bool _LevelDataInited;

	public override ETurntableConnectorGameplayType Type => (ETurntableConnectorGameplayType)Instance.Type;

	public virtual int AssetConfigId => Instance.AssetConfigId;

	public virtual ICircuitConnectLevelData LevelData
	{
		get
		{
			if (_LevelDataInited)
			{
				return _LevelDataCache;
			}
			_LevelDataInited = true;
			_LevelDataCache = ICircuitConnectLevelData.Create(Instance.LevelData);
			return _LevelDataCache;
		}
	}

	public static ICircuitConnect Create(Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICircuitConnect
		{
			Instance = instance.Value
		};
	}
}
