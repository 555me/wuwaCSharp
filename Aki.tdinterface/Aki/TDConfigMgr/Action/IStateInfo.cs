using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.EditorObject;

namespace Aki.TDConfigMgr.Action;

public class IStateInfo : IEditorObject
{
	protected new Aki.TDConfigMgr.Action.Fb.IStateInfo? FbInstance;

	protected new IStateInfo_SetValue? PocoInterface;

	private List<ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	private PosA _PlotPosCache;

	private bool _PlotPosInited;

	private IStateProgramSpecialProcessChangeTeamOptimization _ProgramSpecialProcessCache;

	private bool _ProgramSpecialProcessInited;

	public new virtual string ObjType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ObjType;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ObjType;
		}
		set
		{
			GetOrCreatePoco().ObjType = value;
		}
	}

	public override List<string>? Children
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Children;
			}
			return PocoInterface?.Children;
		}
		set
		{
			GetOrCreatePoco().Children = value;
		}
	}

	public override List<string>? Reference
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Reference;
			}
			return PocoInterface?.Reference;
		}
		set
		{
			GetOrCreatePoco().Reference = value;
		}
	}

	public override List<string>? WeakReference
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WeakReference;
			}
			return PocoInterface?.WeakReference;
		}
		set
		{
			GetOrCreatePoco().WeakReference = value;
		}
	}

	public override string? EdPlannedBranch
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdPlannedBranch;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdPlannedBranch = value;
		}
	}

	public override List<string>? EdTextRef
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTextRef;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTextRef = value;
		}
	}

	public override List<string>? _children
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface._children;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco()._children = value;
		}
	}

	public override List<string>? _reference
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface._reference;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco()._reference = value;
		}
	}

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	public virtual string Name
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Name;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Name;
		}
		set
		{
			GetOrCreatePoco().Name = value;
		}
	}

	public virtual bool? _Folded
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._Folded;
			}
			return PocoInterface?._folded;
		}
		set
		{
			GetOrCreatePoco()._folded = value;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> actions = FbInstance.Actions;
				if (actions != null)
				{
					_ActionsCache = new List<ActionInfo>(actions.Count);
					for (int i = 0; i < actions.Count; i++)
					{
						_ActionsCache.Add(ActionInfo.Create(actions[i]));
					}
				}
			}
			else
			{
				_ActionsCache = PocoInterface?.Actions;
			}
			return _ActionsCache;
		}
		set
		{
			GetOrCreatePoco().Actions = value;
			_ActionsInited = false;
		}
	}

	public virtual bool? KeepBgm
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepBgm;
			}
			return PocoInterface?.KeepBgm;
		}
		set
		{
			GetOrCreatePoco().KeepBgm = value;
		}
	}

	public virtual bool? OnlyPlayOnce
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OnlyPlayOnce;
			}
			return PocoInterface?.OnlyPlayOnce;
		}
		set
		{
			GetOrCreatePoco().OnlyPlayOnce = value;
		}
	}

	public virtual bool? KeepInVehicle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepInVehicle;
			}
			return PocoInterface?.KeepInVehicle;
		}
		set
		{
			GetOrCreatePoco().KeepInVehicle = value;
		}
	}

	public virtual bool? AllowMultiReference
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AllowMultiReference;
			}
			return PocoInterface?.AllowMultiReference;
		}
		set
		{
			GetOrCreatePoco().AllowMultiReference = value;
		}
	}

	public virtual bool? IgnoreInPlotHandBook
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IgnoreInPlotHandBook;
			}
			return PocoInterface?.IgnoreInPlotHandBook;
		}
		set
		{
			GetOrCreatePoco().IgnoreInPlotHandBook = value;
		}
	}

	public virtual bool? DontInterruptMatch
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DontInterruptMatch;
			}
			return PocoInterface?.DontInterruptMatch;
		}
		set
		{
			GetOrCreatePoco().DontInterruptMatch = value;
		}
	}

	public virtual bool? IsPreloadFlow
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsPreloadFlow;
			}
			return PocoInterface?.IsPreloadFlow;
		}
		set
		{
			GetOrCreatePoco().IsPreloadFlow = value;
		}
	}

	public virtual bool? IsClientFlow
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsClientFlow;
			}
			return PocoInterface?.IsClientFlow;
		}
		set
		{
			GetOrCreatePoco().IsClientFlow = value;
		}
	}

	public virtual bool? _ShowImport
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._ShowImport;
			}
			return PocoInterface?._showImport;
		}
		set
		{
			GetOrCreatePoco()._showImport = value;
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
			if (FbInstance != null)
			{
				_PlotPosCache = PosA.Create(FbInstance.PlotPos);
			}
			else
			{
				_PlotPosCache = PocoInterface?.PlotPos;
			}
			return _PlotPosCache;
		}
		set
		{
			GetOrCreatePoco().PlotPos = value;
			_PlotPosInited = false;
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
			if (FbInstance != null)
			{
				_ProgramSpecialProcessCache = IStateProgramSpecialProcessChangeTeamOptimization.Create(FbInstance.ProgramSpecialProcess);
			}
			else
			{
				_ProgramSpecialProcessCache = PocoInterface?.ProgramSpecialProcess;
			}
			return _ProgramSpecialProcessCache;
		}
		set
		{
			GetOrCreatePoco().ProgramSpecialProcess = value;
			_ProgramSpecialProcessInited = false;
		}
	}

	public virtual bool? UseConditionalText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UseConditionalText;
			}
			return PocoInterface?.UseConditionalText;
		}
		set
		{
			GetOrCreatePoco().UseConditionalText = value;
		}
	}

	public virtual List<int>? _SelectedIndexes
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._SelectedIndexes;
			}
			return PocoInterface?._SelectedIndexes;
		}
		set
		{
			GetOrCreatePoco()._SelectedIndexes = value;
		}
	}

	public virtual string? EdPlotNode
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdPlotNode;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdPlotNode = value;
		}
	}

	public virtual bool? EdPlotHandleJump
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdPlotHandleJump;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdPlotHandleJump = value;
		}
	}

	public virtual string? EdPlotFileId
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdPlotFileId;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdPlotFileId = value;
		}
	}

	public virtual int? EdNextPlotKeyId
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdNextPlotKeyId;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdNextPlotKeyId = value;
		}
	}

	private IStateInfo_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStateInfo 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStateInfo_SetValue());
	}

	public static IStateInfo Create(Aki.TDConfigMgr.Action.Fb.IStateInfo? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStateInfo
		{
			FbInstance = instance
		};
	}

	public static IStateInfo CreateFromSetValue(IStateInfo_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStateInfo
		{
			PocoInterface = value
		};
	}

	public new IStateInfo_SetValue ToSetValue()
	{
		return new IStateInfo_SetValue
		{
			ObjType = ObjType,
			Children = Children,
			Reference = Reference,
			WeakReference = WeakReference,
			EdPlannedBranch = EdPlannedBranch,
			EdTextRef = EdTextRef,
			_children = _children,
			_reference = _reference,
			Id = Id,
			Name = Name,
			_folded = _Folded,
			Actions = Actions,
			KeepBgm = KeepBgm,
			OnlyPlayOnce = OnlyPlayOnce,
			KeepInVehicle = KeepInVehicle,
			AllowMultiReference = AllowMultiReference,
			IgnoreInPlotHandBook = IgnoreInPlotHandBook,
			DontInterruptMatch = DontInterruptMatch,
			IsPreloadFlow = IsPreloadFlow,
			IsClientFlow = IsClientFlow,
			_showImport = _ShowImport,
			PlotPos = PlotPos,
			ProgramSpecialProcess = ProgramSpecialProcess,
			UseConditionalText = UseConditionalText,
			_SelectedIndexes = _SelectedIndexes,
			EdPlotNode = EdPlotNode,
			EdPlotHandleJump = EdPlotHandleJump,
			EdPlotFileId = EdPlotFileId,
			EdNextPlotKeyId = EdNextPlotKeyId
		};
	}
}
