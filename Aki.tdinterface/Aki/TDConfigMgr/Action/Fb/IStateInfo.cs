using System.Collections.Generic;
using Aki.TDConfigMgr.EditorObject.Fb;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IStateInfo : IEditorObject
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IStateInfo Instance;

	private List<string>? _ChildrenCache;

	private bool _ChildrenInited;

	private List<string>? _ReferenceCache;

	private bool _ReferenceInited;

	private List<string>? _WeakReferenceCache;

	private bool _WeakReferenceInited;

	private List<ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	private PosA? _PlotPosCache;

	private bool _PlotPosInited;

	private IStateProgramSpecialProcessChangeTeamOptimization? _ProgramSpecialProcessCache;

	private bool _ProgramSpecialProcessInited;

	private List<int>? __SelectedIndexesCache;

	private bool __SelectedIndexesInited;

	public new virtual string ObjType => Instance.ObjType;

	public override List<string>? Children
	{
		get
		{
			if (_ChildrenInited)
			{
				return _ChildrenCache;
			}
			_ChildrenInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int childrenLength = Instance.ChildrenLength;
			_ChildrenCache = new List<string>(childrenLength);
			for (int i = 0; i < childrenLength; i++)
			{
				_ChildrenCache.Add(Instance.Children(i));
			}
			return _ChildrenCache;
		}
	}

	public override List<string>? Reference
	{
		get
		{
			if (_ReferenceInited)
			{
				return _ReferenceCache;
			}
			_ReferenceInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int referenceLength = Instance.ReferenceLength;
			_ReferenceCache = new List<string>(referenceLength);
			for (int i = 0; i < referenceLength; i++)
			{
				_ReferenceCache.Add(Instance.Reference(i));
			}
			return _ReferenceCache;
		}
	}

	public override List<string>? WeakReference
	{
		get
		{
			if (_WeakReferenceInited)
			{
				return _WeakReferenceCache;
			}
			_WeakReferenceInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int weakReferenceLength = Instance.WeakReferenceLength;
			_WeakReferenceCache = new List<string>(weakReferenceLength);
			for (int i = 0; i < weakReferenceLength; i++)
			{
				_WeakReferenceCache.Add(Instance.WeakReference(i));
			}
			return _WeakReferenceCache;
		}
	}

	public override string? EdPlannedBranch => null;

	public override List<string>? EdTextRef => null;

	public override List<string>? _children => null;

	public override List<string>? _reference => null;

	public virtual int Id => Instance.Id;

	public virtual string Name => Instance.Name;

	public virtual bool? _Folded
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance._Folded;
		}
	}

	public virtual List<ActionInfo> Actions
	{
		get
		{
			if (_ActionsInited)
			{
				return _ActionsCache;
			}
			_ActionsInited = true;
			int actionsLength = Instance.ActionsLength;
			_ActionsCache = new List<ActionInfo>(actionsLength);
			for (int i = 0; i < actionsLength; i++)
			{
				_ActionsCache.Add(ActionInfo.Create(Instance.Actions(i)));
			}
			return _ActionsCache;
		}
	}

	public virtual bool? KeepBgm
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.KeepBgm;
		}
	}

	public virtual bool? OnlyPlayOnce
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.OnlyPlayOnce;
		}
	}

	public virtual bool? KeepInVehicle
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.KeepInVehicle;
		}
	}

	public virtual bool? AllowMultiReference
	{
		get
		{
			if ((Instance.NullMask & 0x80) == 0)
			{
				return null;
			}
			return Instance.AllowMultiReference;
		}
	}

	public virtual bool? IgnoreInPlotHandBook
	{
		get
		{
			if ((Instance.NullMask & 0x100) == 0)
			{
				return null;
			}
			return Instance.IgnoreInPlotHandBook;
		}
	}

	public virtual bool? DontInterruptMatch
	{
		get
		{
			if ((Instance.NullMask & 0x200) == 0)
			{
				return null;
			}
			return Instance.DontInterruptMatch;
		}
	}

	public virtual bool? IsPreloadFlow
	{
		get
		{
			if ((Instance.NullMask & 0x400) == 0)
			{
				return null;
			}
			return Instance.IsPreloadFlow;
		}
	}

	public virtual bool? IsClientFlow
	{
		get
		{
			if ((Instance.NullMask & 0x800) == 0)
			{
				return null;
			}
			return Instance.IsClientFlow;
		}
	}

	public virtual bool? _ShowImport
	{
		get
		{
			if ((Instance.NullMask & 0x1000) == 0)
			{
				return null;
			}
			return Instance._ShowImport;
		}
	}

	public virtual PosA? PlotPos
	{
		get
		{
			if (_PlotPosInited)
			{
				return _PlotPosCache;
			}
			_PlotPosInited = true;
			_PlotPosCache = PosA.Create(Instance.PlotPos);
			return _PlotPosCache;
		}
	}

	public virtual IStateProgramSpecialProcessChangeTeamOptimization? ProgramSpecialProcess
	{
		get
		{
			if (_ProgramSpecialProcessInited)
			{
				return _ProgramSpecialProcessCache;
			}
			_ProgramSpecialProcessInited = true;
			_ProgramSpecialProcessCache = IStateProgramSpecialProcessChangeTeamOptimization.Create(Instance.ProgramSpecialProcess);
			return _ProgramSpecialProcessCache;
		}
	}

	public virtual bool? UseConditionalText
	{
		get
		{
			if ((Instance.NullMask & 0x2000) == 0)
			{
				return null;
			}
			return Instance.UseConditionalText;
		}
	}

	public virtual List<int>? _SelectedIndexes
	{
		get
		{
			if (__SelectedIndexesInited)
			{
				return __SelectedIndexesCache;
			}
			__SelectedIndexesInited = true;
			if ((Instance.NullMask & 0x4000) == 0)
			{
				return null;
			}
			int selectedIndexesLength = Instance._SelectedIndexesLength;
			__SelectedIndexesCache = new List<int>(selectedIndexesLength);
			for (int i = 0; i < selectedIndexesLength; i++)
			{
				__SelectedIndexesCache.Add(Instance._SelectedIndexes(i));
			}
			return __SelectedIndexesCache;
		}
	}

	public virtual string? EdPlotNode => null;

	public virtual bool? EdPlotHandleJump => null;

	public virtual string? EdPlotFileId => null;

	public virtual int? EdNextPlotKeyId => null;

	public static IStateInfo Create(Aki.UniverseEditor.Interface.Fbs.Action.IStateInfo? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStateInfo
		{
			Instance = instance.Value
		};
	}
}
