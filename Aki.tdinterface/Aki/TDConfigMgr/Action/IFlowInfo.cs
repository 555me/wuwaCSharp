using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.EditorObject;

namespace Aki.TDConfigMgr.Action;

public class IFlowInfo : IEditorObject
{
	protected new Aki.TDConfigMgr.Action.Fb.IFlowInfo? FbInstance;

	protected new IFlowInfo_SetValue? PocoInterface;

	private List<IStateInfo> _StatesCache;

	private bool _StatesInited;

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

	public virtual int? DungeonId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DungeonId;
			}
			return PocoInterface?.DungeonId;
		}
		set
		{
			GetOrCreatePoco().DungeonId = value;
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

	public virtual int? _SelectedStateId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._SelectedStateId;
			}
			return PocoInterface?._selectedStateId;
		}
		set
		{
			GetOrCreatePoco()._selectedStateId = value;
		}
	}

	public virtual List<int>? _SelectedStateIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._SelectedStateIds;
			}
			return PocoInterface?._selectedStateIds;
		}
		set
		{
			GetOrCreatePoco()._selectedStateIds = value;
		}
	}

	public virtual IVarContext? VarContext
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VarContext;
			}
			return PocoInterface?.VarContext;
		}
		set
		{
			GetOrCreatePoco().VarContext = value;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IStateInfo> states = FbInstance.States;
				if (states != null)
				{
					_StatesCache = new List<IStateInfo>(states.Count);
					for (int i = 0; i < states.Count; i++)
					{
						_StatesCache.Add(IStateInfo.Create(states[i]));
					}
				}
			}
			else
			{
				_StatesCache = PocoInterface?.States;
			}
			return _StatesCache;
		}
		set
		{
			GetOrCreatePoco().States = value;
			_StatesInited = false;
		}
	}

	public virtual bool? EdIsReserved
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsReserved;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsReserved = value;
		}
	}

	private IFlowInfo_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowInfo 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowInfo_SetValue());
	}

	public static IFlowInfo Create(Aki.TDConfigMgr.Action.Fb.IFlowInfo? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowInfo
		{
			FbInstance = instance
		};
	}

	public static IFlowInfo CreateFromSetValue(IFlowInfo_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowInfo
		{
			PocoInterface = value
		};
	}

	public new IFlowInfo_SetValue ToSetValue()
	{
		return new IFlowInfo_SetValue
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
			DungeonId = DungeonId,
			_folded = _Folded,
			_selectedStateId = _SelectedStateId,
			_selectedStateIds = _SelectedStateIds,
			VarContext = VarContext,
			States = States,
			EdIsReserved = EdIsReserved
		};
	}
}
