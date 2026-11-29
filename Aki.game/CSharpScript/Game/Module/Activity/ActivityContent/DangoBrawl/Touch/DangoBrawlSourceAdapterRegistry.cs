using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Platform;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

public class DangoBrawlSourceAdapterRegistry
{
	private readonly Dictionary<EDragSourceKind, IDragSourceAdapter> Adapters = new Dictionary<EDragSourceKind, IDragSourceAdapter>();

	public DangoBrawlSourceAdapterRegistry(ActivityDangoBrawlData data, DragContext context, DangoBrawlPlatformState platformState)
	{
		IDragSourceAdapter[] array = new IDragSourceAdapter[3]
		{
			new BagSourceAdapter(data, context, platformState),
			new BenchSourceAdapter(data, context, platformState),
			new ShopSourceAdapter(data, context, platformState)
		};
		foreach (IDragSourceAdapter dragSourceAdapter in array)
		{
			Adapters[dragSourceAdapter.Kind] = dragSourceAdapter;
		}
	}

	public IDragSourceAdapter? Get(EDragSourceKind kind)
	{
		if (!Adapters.TryGetValue(kind, out IDragSourceAdapter value))
		{
			return null;
		}
		return value;
	}
}
