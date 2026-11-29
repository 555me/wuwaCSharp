using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.EditorObject;

namespace Aki.TDConfigMgr.EditorObject.Fb;

public class IEditorObject
{
	private Aki.UniverseEditor.Interface.Fbs.EditorObject.IEditorObject Instance;

	private List<string>? _ChildrenCache;

	private bool _ChildrenInited;

	private List<string>? _ReferenceCache;

	private bool _ReferenceInited;

	private List<string>? _WeakReferenceCache;

	private bool _WeakReferenceInited;

	public virtual TEditorObjectType ObjType => (TEditorObjectType)Instance.ObjType;

	public virtual List<string>? Children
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

	public virtual List<string>? Reference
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

	public virtual List<string>? WeakReference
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

	public virtual string? EdPlannedBranch => null;

	public virtual List<string>? EdTextRef => null;

	public virtual List<string>? _children => null;

	public virtual List<string>? _reference => null;

	public static IEditorObject Create(Aki.UniverseEditor.Interface.Fbs.EditorObject.IEditorObject? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEditorObject
		{
			Instance = instance.Value
		};
	}
}
