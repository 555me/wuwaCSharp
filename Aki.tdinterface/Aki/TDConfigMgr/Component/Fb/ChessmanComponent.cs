using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ChessmanComponent : IComponentBase
{
	private IChessmanComponent Instance;

	private List<ActionInfo>? _StartMovingActionsCache;

	private bool _StartMovingActionsInited;

	private List<ActionInfo>? _EndMovingActionsCache;

	private bool _EndMovingActionsInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual List<ActionInfo>? StartMovingActions
	{
		get
		{
			if (_StartMovingActionsInited)
			{
				return _StartMovingActionsCache;
			}
			_StartMovingActionsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int startMovingActionsLength = Instance.StartMovingActionsLength;
			_StartMovingActionsCache = new List<ActionInfo>(startMovingActionsLength);
			for (int i = 0; i < startMovingActionsLength; i++)
			{
				_StartMovingActionsCache.Add(ActionInfo.Create(Instance.StartMovingActions(i)));
			}
			return _StartMovingActionsCache;
		}
	}

	public virtual List<ActionInfo>? EndMovingActions
	{
		get
		{
			if (_EndMovingActionsInited)
			{
				return _EndMovingActionsCache;
			}
			_EndMovingActionsInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int endMovingActionsLength = Instance.EndMovingActionsLength;
			_EndMovingActionsCache = new List<ActionInfo>(endMovingActionsLength);
			for (int i = 0; i < endMovingActionsLength; i++)
			{
				_EndMovingActionsCache.Add(ActionInfo.Create(Instance.EndMovingActions(i)));
			}
			return _EndMovingActionsCache;
		}
	}

	public static ChessmanComponent Create(IChessmanComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChessmanComponent
		{
			Instance = instance.Value
		};
	}
}
