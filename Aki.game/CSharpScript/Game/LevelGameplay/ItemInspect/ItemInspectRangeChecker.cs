using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect;

public abstract class ItemInspectRangeChecker
{
	protected readonly Vector Location = Vector.Create();

	protected readonly Rotator Rotation = Rotator.Create();

	public static ItemInspectRangeChecker? Create(ERangeCheckType shapeType, IShapeParams @params, IVector location, IRotator rotation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ItemInspectRangeChecker itemInspectRangeChecker = null;
		if ((int)shapeType == 0)
		{
			itemInspectRangeChecker = new ConeRangeChecker();
		}
		if (itemInspectRangeChecker == null)
		{
			return null;
		}
		itemInspectRangeChecker.Init(@params, location, rotation);
		return itemInspectRangeChecker;
	}

	public abstract bool IsPointInside(IVector point);

	public abstract void DebugDraw();

	private void Init(IShapeParams @params, IVector location, IRotator rotation)
	{
		Location.DeepCopy(location);
		Rotation.DeepCopy(rotation);
		OnInit(@params);
	}

	protected abstract void OnInit(IShapeParams @params);
}
