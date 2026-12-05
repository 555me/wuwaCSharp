using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientGroupAiCommunicate : IExecClientBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientGroupAiCommunicate Instance;

	private Aki.TDConfigMgr.Action.IGroupAiCommunicateMode _OptionCache;

	private bool _OptionInited;

	public override EExecClientBattleActionType Type => (EExecClientBattleActionType)Instance.Type;

	public virtual int GroupEntityId => Instance.GroupEntityId;

	public virtual Aki.TDConfigMgr.Action.IGroupAiCommunicateMode Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			_OptionCache = ActionReadHelper.ReadIClientGroupAiCommunicate_Option(Instance);
			return _OptionCache;
		}
	}

	public static IClientGroupAiCommunicate Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientGroupAiCommunicate? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientGroupAiCommunicate
		{
			Instance = instance.Value
		};
	}
}
