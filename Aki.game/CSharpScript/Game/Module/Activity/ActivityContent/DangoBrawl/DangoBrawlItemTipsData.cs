using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlItemTipsData
{
	public int ItemId;

	public EDangoBrawlItemTipsFrom From;

	public int? ItemUid;

	public float? GridSize;

	public UUIItem? GridItem;

	public float? ChangeY;

	public Vector? FixedLocation;

	public bool? ShowCombine;

	public bool? ShowSell;

	public int? Damage;

	public int? Cd;

	public int? Cost;

	public EDangoBrawlTipsOperationMode OperationMode;

	public PanelPos? ItemLeftTopPos;
}
