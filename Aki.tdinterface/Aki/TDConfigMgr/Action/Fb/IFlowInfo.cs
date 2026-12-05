using System.Collections.Generic;
using Aki.TDConfigMgr.EditorObject.Fb;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowInfo : IEditorObject
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowInfo Instance;

	private List<string>? _ChildrenCache;

	private bool _ChildrenInited;

	private List<string>? _ReferenceCache;

	private bool _ReferenceInited;

	private List<string>? _WeakReferenceCache;

	private bool _WeakReferenceInited;

	private List<int>? __SelectedStateIdsCache;

	private bool __SelectedStateIdsInited;

	private Aki.TDConfigMgr.Action.IVarContext _VarContextCache;

	private bool _VarContextInited;

	private List<IStateInfo> _StatesCache;

	private bool _StatesInited;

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

	public virtual int? DungeonId
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.DungeonId;
		}
	}

	public virtual bool? _Folded
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance._Folded;
		}
	}

	public virtual int? _SelectedStateId
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance._SelectedStateId;
		}
	}

	public virtual List<int>? _SelectedStateIds
	{
		get
		{
			if (__SelectedStateIdsInited)
			{
				return __SelectedStateIdsCache;
			}
			__SelectedStateIdsInited = true;
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			int selectedStateIdsLength = Instance._SelectedStateIdsLength;
			__SelectedStateIdsCache = new List<int>(selectedStateIdsLength);
			for (int i = 0; i < selectedStateIdsLength; i++)
			{
				__SelectedStateIdsCache.Add(Instance._SelectedStateIds(i));
			}
			return __SelectedStateIdsCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IVarContext VarContext
	{
		get
		{
			if (_VarContextInited)
			{
				return _VarContextCache;
			}
			_VarContextInited = true;
			_VarContextCache = ActionReadHelper.ReadIFlowInfo_VarContext(Instance);
			return _VarContextCache;
		}
	}

	public virtual List<IStateInfo> States
	{
		get
		{
			if (_StatesInited)
			{
				return _StatesCache;
			}
			_StatesInited = true;
			int statesLength = Instance.StatesLength;
			_StatesCache = new List<IStateInfo>(statesLength);
			for (int i = 0; i < statesLength; i++)
			{
				_StatesCache.Add(IStateInfo.Create(Instance.States(i)));
			}
			return _StatesCache;
		}
	}

	public virtual bool? EdIsReserved => null;

	public static IFlowInfo Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowInfo? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowInfo
		{
			Instance = instance.Value
		};
	}
}
