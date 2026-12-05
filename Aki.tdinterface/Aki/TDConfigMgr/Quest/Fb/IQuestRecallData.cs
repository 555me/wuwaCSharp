using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestRecallData : IRecallData
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestRecallData Instance;

	private IQuestRecallConfig? _RecallConfigCache;

	private bool _RecallConfigInited;

	public override ERecallDataType Type => (ERecallDataType)Instance.Type;

	public override int Id => Instance.Id;

	public virtual IQuestRecallConfig RecallConfig
	{
		get
		{
			if (_RecallConfigInited)
			{
				return _RecallConfigCache;
			}
			_RecallConfigInited = true;
			_RecallConfigCache = IQuestRecallConfig.Create(Instance.RecallConfig);
			return _RecallConfigCache;
		}
	}

	public static IQuestRecallData Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestRecallData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestRecallData
		{
			Instance = instance.Value
		};
	}
}
