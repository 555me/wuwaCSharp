using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITriggerDialogues : IInteractEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITriggerDialogues Instance;

	private List<string> _TalksCache;

	private bool _TalksInited;

	private IFocusObject? _FocusObjectCache;

	private bool _FocusObjectInited;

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

	public virtual List<string> Talks
	{
		get
		{
			if (_TalksInited)
			{
				return _TalksCache;
			}
			_TalksInited = true;
			int talksLength = Instance.TalksLength;
			_TalksCache = new List<string>(talksLength);
			for (int i = 0; i < talksLength; i++)
			{
				_TalksCache.Add(Instance.Talks(i));
			}
			return _TalksCache;
		}
	}

	public virtual IFocusObject? FocusObject
	{
		get
		{
			if (_FocusObjectInited)
			{
				return _FocusObjectCache;
			}
			_FocusObjectInited = true;
			_FocusObjectCache = IFocusObject.Create(Instance.FocusObject);
			return _FocusObjectCache;
		}
	}

	public static ITriggerDialogues Create(Aki.UniverseEditor.Interface.Fbs.Action.ITriggerDialogues? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITriggerDialogues
		{
			Instance = instance.Value
		};
	}
}
