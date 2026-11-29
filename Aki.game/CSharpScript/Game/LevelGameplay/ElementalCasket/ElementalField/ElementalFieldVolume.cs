using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public static class ElementalFieldVolume
{
	public static IElementalFieldVolume? createElementalFieldVolumeFromSnapshot(ISceneItemElementalFieldSnapshot<ESceneItemElementalFieldShapeType> snapshot)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		switch (snapshot.ShapeType)
		{
		case ESceneItemElementalFieldShapeType.Sphere:
		{
			ISceneItemElementalFieldSphereSnapshot sceneItemElementalFieldSphereSnapshot = snapshot as ISceneItemElementalFieldSphereSnapshot;
			return new SphereVolume(sceneItemElementalFieldSphereSnapshot.Center.X, sceneItemElementalFieldSphereSnapshot.Center.Y, sceneItemElementalFieldSphereSnapshot.Center.Z, sceneItemElementalFieldSphereSnapshot.SphereRadius);
		}
		case ESceneItemElementalFieldShapeType.Cone:
			return new ConeVolume(snapshot as ISceneItemElementalFieldConeSnapshot);
		case ESceneItemElementalFieldShapeType.Box:
		{
			ISceneItemElementalFieldBoxSnapshot sceneItemElementalFieldBoxSnapshot = snapshot as ISceneItemElementalFieldBoxSnapshot;
			return new BoxVolume(sceneItemElementalFieldBoxSnapshot.Center.X, sceneItemElementalFieldBoxSnapshot.Center.Y, sceneItemElementalFieldBoxSnapshot.Center.Z, sceneItemElementalFieldBoxSnapshot.BoxSize.X, sceneItemElementalFieldBoxSnapshot.BoxSize.Y, sceneItemElementalFieldBoxSnapshot.BoxSize.Z);
		}
		default:
			return null;
		}
	}

	public static IElementalFieldVolume? createElementalFieldVolumeFromShapeComp(UKuroFastCollisionShapeComponent? shape)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (shape == null || !((UnrealObject)shape).IsValid())
		{
			return null;
		}
		FVectorDouble val = ElementalCasketHelper.ComputeShapeCenterLocation(shape);
		ECollisionShapeKind kind = shape.Kind;
		if ((int)kind != 0)
		{
			if ((int)kind == 1)
			{
				return new BoxVolume(val.X, val.Y, val.Z, shape.HalfExtent.X, shape.HalfExtent.Y, shape.HalfExtent.Z);
			}
			return null;
		}
		return new SphereVolume(val.X, val.Y, val.Z, shape.Radius);
	}
}
