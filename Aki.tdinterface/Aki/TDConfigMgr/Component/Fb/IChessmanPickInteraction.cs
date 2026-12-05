using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IChessmanPickInteraction : IPickInteraction
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IChessmanPickInteraction Instance;

	private List<ActionInfo>? _CheckedActionsCache;

	private bool _CheckedActionsInited;

	private List<ActionInfo>? _UncheckedActionsCache;

	private bool _UncheckedActionsInited;

	public override EPickInteraction Type => (EPickInteraction)Instance.Type;

	public override List<ActionInfo>? CheckedActions
	{
		get
		{
			if (_CheckedActionsInited)
			{
				return _CheckedActionsCache;
			}
			_CheckedActionsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int checkedActionsLength = Instance.CheckedActionsLength;
			_CheckedActionsCache = new List<ActionInfo>(checkedActionsLength);
			for (int i = 0; i < checkedActionsLength; i++)
			{
				_CheckedActionsCache.Add(ActionInfo.Create(Instance.CheckedActions(i)));
			}
			return _CheckedActionsCache;
		}
	}

	public override List<ActionInfo>? UncheckedActions
	{
		get
		{
			if (_UncheckedActionsInited)
			{
				return _UncheckedActionsCache;
			}
			_UncheckedActionsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int uncheckedActionsLength = Instance.UncheckedActionsLength;
			_UncheckedActionsCache = new List<ActionInfo>(uncheckedActionsLength);
			for (int i = 0; i < uncheckedActionsLength; i++)
			{
				_UncheckedActionsCache.Add(ActionInfo.Create(Instance.UncheckedActions(i)));
			}
			return _UncheckedActionsCache;
		}
	}

	public virtual int TargetChessboard => Instance.TargetChessboard;

	public virtual string? AvailablePosEffect => Instance.AvailablePosEffect;

	public static IChessmanPickInteraction Create(Aki.UniverseEditor.Interface.Fbs.Component.IChessmanPickInteraction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChessmanPickInteraction
		{
			Instance = instance.Value
		};
	}
}
