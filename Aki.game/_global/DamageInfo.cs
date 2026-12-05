using System;

public class DamageInfo
{
	public float Damage;

	public int ElementId;

	public Nullable DamagePosition;

	public Vector BaseLocation = Vector.Create(0.0, 0.0, 0.0);

	public bool IsOwnPlayer;

	public bool IsCritical;

	public bool IsCure;

	public int DamageTextId;

	public string DamageText = "";

	public int DamageTextAreaId;

	public int EntityId;

	public bool EnableOptimization;

	public bool Valid;
}
