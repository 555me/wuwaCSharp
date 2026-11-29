using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlDropZone
{
	public EDragTargetKind Kind;

	public UUIItem HitItem;

	public IDangoBrawlBagDropZoneExtra? BagExtra;

	public IDangoBrawlBenchDropZoneExtra? BenchExtra;

	public IDangoBrawlShopDropZoneExtra? Shop;
}
