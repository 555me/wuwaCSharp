using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

public class DangoBrawlItemViewRegistry
{
	private readonly Dictionary<int, IDangoBrawlDraggableView> Views = new Dictionary<int, IDangoBrawlDraggableView>();

	private readonly Dictionary<int, ICombineLineOwner> LineOwners = new Dictionary<int, ICombineLineOwner>();

	private readonly Dictionary<int, IDragVisual> PendingProxies = new Dictionary<int, IDragVisual>();

	private readonly Dictionary<EDragTargetKind, IDangoBrawlItemZone> ItemZones = new Dictionary<EDragTargetKind, IDangoBrawlItemZone>();

	private readonly Dictionary<EDangoBrawlTemplateType, UUIItem> ProxyTemplates = new Dictionary<EDangoBrawlTemplateType, UUIItem>();

	private DangoBrawlBackpackView? BackpackView;

	public void Start()
	{
	}

	public void Stop()
	{
		Views.Clear();
		LineOwners.Clear();
		foreach (IDragVisual value in PendingProxies.Values)
		{
			value.Destroy();
		}
		PendingProxies.Clear();
		ItemZones.Clear();
		ProxyTemplates.Clear();
		BackpackView = null;
	}

	public void Register(int uid, IDangoBrawlDraggableView view)
	{
		if (uid > 0)
		{
			Views[uid] = view;
		}
	}

	public void Unregister(int uid)
	{
		Views.Remove(uid);
	}

	public IDangoBrawlDraggableView? GetView(int uid)
	{
		if (!Views.TryGetValue(uid, out IDangoBrawlDraggableView value))
		{
			return null;
		}
		return value;
	}

	public DangoBrawlItemBase? GetItemData(int uid)
	{
		if (!Views.TryGetValue(uid, out IDangoBrawlDraggableView value))
		{
			return null;
		}
		return value.MyItemData;
	}

	public void RegisterBackpackView(DangoBrawlBackpackView view)
	{
		BackpackView = view;
	}

	public void UnregisterBackpackView(DangoBrawlBackpackView view)
	{
		if (BackpackView == view)
		{
			BackpackView = null;
		}
	}

	public DangoBrawlBackpackView? GetBackpackView()
	{
		return BackpackView;
	}

	public void RegisterItemZone(EDragTargetKind kind, IDangoBrawlItemZone zone)
	{
		ItemZones[kind] = zone;
	}

	public void UnregisterItemZone(EDragTargetKind kind)
	{
		ItemZones.Remove(kind);
	}

	public IDangoBrawlItemZone? GetItemZone(EDragTargetKind kind)
	{
		if (!ItemZones.TryGetValue(kind, out IDangoBrawlItemZone value))
		{
			return null;
		}
		return value;
	}

	public void RegisterLineOwner(int uid, ICombineLineOwner owner)
	{
		if (uid > 0)
		{
			LineOwners[uid] = owner;
		}
	}

	public void UnregisterLineOwner(int uid, ICombineLineOwner owner)
	{
		if (LineOwners.TryGetValue(uid, out ICombineLineOwner value) && value == owner)
		{
			LineOwners.Remove(uid);
		}
	}

	public ICombineLineOwner? GetLineOwner(int uid)
	{
		if (!LineOwners.TryGetValue(uid, out ICombineLineOwner value))
		{
			return null;
		}
		return value;
	}

	public void RegisterPendingProxy(int slotUid, IDragVisual proxy)
	{
		if (slotUid > 0)
		{
			if (PendingProxies.TryGetValue(slotUid, out IDragVisual value))
			{
				value.Destroy();
			}
			PendingProxies[slotUid] = proxy;
		}
	}

	public IDragVisual? ConsumePendingProxy(int slotUid)
	{
		if (!PendingProxies.TryGetValue(slotUid, out IDragVisual value))
		{
			return null;
		}
		PendingProxies.Remove(slotUid);
		return value;
	}

	public bool HasPendingProxy(int slotUid)
	{
		return PendingProxies.ContainsKey(slotUid);
	}

	public void SetProxyTemplate(EDangoBrawlTemplateType type, UUIItem template)
	{
		ProxyTemplates[type] = template;
	}

	public UUIItem? GetProxyTemplate(EDangoBrawlTemplateType type)
	{
		if (!ProxyTemplates.TryGetValue(type, out UUIItem value))
		{
			return null;
		}
		return value;
	}
}
