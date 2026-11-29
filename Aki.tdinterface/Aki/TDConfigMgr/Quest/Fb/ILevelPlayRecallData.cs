using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ILevelPlayRecallData : IRecallData
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ILevelPlayRecallData Instance;

	private ILevelPlayRecallConfig? _RecallConfigCache;

	private bool _RecallConfigInited;

	public override ERecallDataType Type => (ERecallDataType)Instance.Type;

	public override int Id => Instance.Id;

	public virtual ILevelPlayRecallConfig RecallConfig
	{
		get
		{
			if (_RecallConfigInited)
			{
				return _RecallConfigCache;
			}
			_RecallConfigInited = true;
			_RecallConfigCache = ILevelPlayRecallConfig.Create(Instance.RecallConfig);
			return _RecallConfigCache;
		}
	}

	public static ILevelPlayRecallData Create(Aki.UniverseEditor.Interface.Fbs.Quest.ILevelPlayRecallData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILevelPlayRecallData
		{
			Instance = instance.Value
		};
	}
}
