using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ILevelSequenceSectionInfo
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ILevelSequenceSectionInfo Instance;

	private List<string>? _LoopStatesCache;

	private bool _LoopStatesInited;

	private List<ActionInfo>? _ActionListCache;

	private bool _ActionListInited;

	public virtual ELevelSequenceSectionType Type => (ELevelSequenceSectionType)Instance.Type;

	public virtual string Key => Instance.Key;

	public virtual int FrameId => Instance.FrameId;

	public virtual string? State => Instance.State;

	public virtual List<string>? LoopStates
	{
		get
		{
			if (_LoopStatesInited)
			{
				return _LoopStatesCache;
			}
			_LoopStatesInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int loopStatesLength = Instance.LoopStatesLength;
			_LoopStatesCache = new List<string>(loopStatesLength);
			for (int i = 0; i < loopStatesLength; i++)
			{
				_LoopStatesCache.Add(Instance.LoopStates(i));
			}
			return _LoopStatesCache;
		}
	}

	public virtual List<ActionInfo>? ActionList
	{
		get
		{
			if (_ActionListInited)
			{
				return _ActionListCache;
			}
			_ActionListInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int actionListLength = Instance.ActionListLength;
			_ActionListCache = new List<ActionInfo>(actionListLength);
			for (int i = 0; i < actionListLength; i++)
			{
				_ActionListCache.Add(ActionInfo.Create(Instance.ActionList(i)));
			}
			return _ActionListCache;
		}
	}

	public static ILevelSequenceSectionInfo Create(Aki.UniverseEditor.Interface.Fbs.Component.ILevelSequenceSectionInfo? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILevelSequenceSectionInfo
		{
			Instance = instance.Value
		};
	}
}
