using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITriggerVoiceDialogues : IInteractEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITriggerVoiceDialogues Instance;

	private PlayFlow? _FlowCache;

	private bool _FlowInited;

	public override EInteractEffectType Type => (EInteractEffectType)Instance.Type;

	public override float? DelayTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DelayTime;
		}
	}

	public virtual PlayFlow Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			_FlowCache = PlayFlow.Create(Instance.Flow);
			return _FlowCache;
		}
	}

	public virtual bool? ShowTalker
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.ShowTalker;
		}
	}

	public static ITriggerVoiceDialogues Create(Aki.UniverseEditor.Interface.Fbs.Action.ITriggerVoiceDialogues? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITriggerVoiceDialogues
		{
			Instance = instance.Value
		};
	}
}
