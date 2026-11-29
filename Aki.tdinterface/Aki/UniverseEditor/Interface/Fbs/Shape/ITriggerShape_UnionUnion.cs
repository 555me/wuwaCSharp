using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ITriggerShape_UnionUnion
{
	public ITriggerShape_Union Type { get; set; }

	public object Value { get; set; }

	public ITriggerShape_UnionUnion()
	{
		Type = ITriggerShape_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITriggerShapeT AsITriggerShape()
	{
		return As<ITriggerShapeT>();
	}

	public static ITriggerShape_UnionUnion FromITriggerShape(ITriggerShapeT _itriggershape)
	{
		return new ITriggerShape_UnionUnion
		{
			Type = ITriggerShape_Union.ITriggerShape,
			Value = _itriggershape
		};
	}

	public IBoxTriggerShapeT AsIBoxTriggerShape()
	{
		return As<IBoxTriggerShapeT>();
	}

	public static ITriggerShape_UnionUnion FromIBoxTriggerShape(IBoxTriggerShapeT _iboxtriggershape)
	{
		return new ITriggerShape_UnionUnion
		{
			Type = ITriggerShape_Union.IBoxTriggerShape,
			Value = _iboxtriggershape
		};
	}

	public ISphereTriggerShapeT AsISphereTriggerShape()
	{
		return As<ISphereTriggerShapeT>();
	}

	public static ITriggerShape_UnionUnion FromISphereTriggerShape(ISphereTriggerShapeT _ispheretriggershape)
	{
		return new ITriggerShape_UnionUnion
		{
			Type = ITriggerShape_Union.ISphereTriggerShape,
			Value = _ispheretriggershape
		};
	}

	public IHollowSphereTriggerShapeT AsIHollowSphereTriggerShape()
	{
		return As<IHollowSphereTriggerShapeT>();
	}

	public static ITriggerShape_UnionUnion FromIHollowSphereTriggerShape(IHollowSphereTriggerShapeT _ihollowspheretriggershape)
	{
		return new ITriggerShape_UnionUnion
		{
			Type = ITriggerShape_Union.IHollowSphereTriggerShape,
			Value = _ihollowspheretriggershape
		};
	}

	public ICylinderTriggerShapeT AsICylinderTriggerShape()
	{
		return As<ICylinderTriggerShapeT>();
	}

	public static ITriggerShape_UnionUnion FromICylinderTriggerShape(ICylinderTriggerShapeT _icylindertriggershape)
	{
		return new ITriggerShape_UnionUnion
		{
			Type = ITriggerShape_Union.ICylinderTriggerShape,
			Value = _icylindertriggershape
		};
	}

	public IHollowCylinderTriggerShapeT AsIHollowCylinderTriggerShape()
	{
		return As<IHollowCylinderTriggerShapeT>();
	}

	public static ITriggerShape_UnionUnion FromIHollowCylinderTriggerShape(IHollowCylinderTriggerShapeT _ihollowcylindertriggershape)
	{
		return new ITriggerShape_UnionUnion
		{
			Type = ITriggerShape_Union.IHollowCylinderTriggerShape,
			Value = _ihollowcylindertriggershape
		};
	}

	public IConeTriggerShapeT AsIConeTriggerShape()
	{
		return As<IConeTriggerShapeT>();
	}

	public static ITriggerShape_UnionUnion FromIConeTriggerShape(IConeTriggerShapeT _iconetriggershape)
	{
		return new ITriggerShape_UnionUnion
		{
			Type = ITriggerShape_Union.IConeTriggerShape,
			Value = _iconetriggershape
		};
	}

	public IVolumeTriggerShapeT AsIVolumeTriggerShape()
	{
		return As<IVolumeTriggerShapeT>();
	}

	public static ITriggerShape_UnionUnion FromIVolumeTriggerShape(IVolumeTriggerShapeT _ivolumetriggershape)
	{
		return new ITriggerShape_UnionUnion
		{
			Type = ITriggerShape_Union.IVolumeTriggerShape,
			Value = _ivolumetriggershape
		};
	}

	public IActorRefVolumeT AsIActorRefVolume()
	{
		return As<IActorRefVolumeT>();
	}

	public static ITriggerShape_UnionUnion FromIActorRefVolume(IActorRefVolumeT _iactorrefvolume)
	{
		return new ITriggerShape_UnionUnion
		{
			Type = ITriggerShape_Union.IActorRefVolume,
			Value = _iactorrefvolume
		};
	}

	public IActorCollisionTriggerShapeT AsIActorCollisionTriggerShape()
	{
		return As<IActorCollisionTriggerShapeT>();
	}

	public static ITriggerShape_UnionUnion FromIActorCollisionTriggerShape(IActorCollisionTriggerShapeT _iactorcollisiontriggershape)
	{
		return new ITriggerShape_UnionUnion
		{
			Type = ITriggerShape_Union.IActorCollisionTriggerShape,
			Value = _iactorcollisiontriggershape
		};
	}

	public ICombinationTriggerShapeT AsICombinationTriggerShape()
	{
		return As<ICombinationTriggerShapeT>();
	}

	public static ITriggerShape_UnionUnion FromICombinationTriggerShape(ICombinationTriggerShapeT _icombinationtriggershape)
	{
		return new ITriggerShape_UnionUnion
		{
			Type = ITriggerShape_Union.ICombinationTriggerShape,
			Value = _icombinationtriggershape
		};
	}

	public ISpotlightTriggerShapeT AsISpotlightTriggerShape()
	{
		return As<ISpotlightTriggerShapeT>();
	}

	public static ITriggerShape_UnionUnion FromISpotlightTriggerShape(ISpotlightTriggerShapeT _ispotlighttriggershape)
	{
		return new ITriggerShape_UnionUnion
		{
			Type = ITriggerShape_Union.ISpotlightTriggerShape,
			Value = _ispotlighttriggershape
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITriggerShape_UnionUnion _o)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITriggerShape_Union.ITriggerShape => ITriggerShape.Pack(builder, _o.AsITriggerShape()).Value, 
			ITriggerShape_Union.IBoxTriggerShape => IBoxTriggerShape.Pack(builder, _o.AsIBoxTriggerShape()).Value, 
			ITriggerShape_Union.ISphereTriggerShape => ISphereTriggerShape.Pack(builder, _o.AsISphereTriggerShape()).Value, 
			ITriggerShape_Union.IHollowSphereTriggerShape => IHollowSphereTriggerShape.Pack(builder, _o.AsIHollowSphereTriggerShape()).Value, 
			ITriggerShape_Union.ICylinderTriggerShape => ICylinderTriggerShape.Pack(builder, _o.AsICylinderTriggerShape()).Value, 
			ITriggerShape_Union.IHollowCylinderTriggerShape => IHollowCylinderTriggerShape.Pack(builder, _o.AsIHollowCylinderTriggerShape()).Value, 
			ITriggerShape_Union.IConeTriggerShape => IConeTriggerShape.Pack(builder, _o.AsIConeTriggerShape()).Value, 
			ITriggerShape_Union.IVolumeTriggerShape => IVolumeTriggerShape.Pack(builder, _o.AsIVolumeTriggerShape()).Value, 
			ITriggerShape_Union.IActorRefVolume => IActorRefVolume.Pack(builder, _o.AsIActorRefVolume()).Value, 
			ITriggerShape_Union.IActorCollisionTriggerShape => IActorCollisionTriggerShape.Pack(builder, _o.AsIActorCollisionTriggerShape()).Value, 
			ITriggerShape_Union.ICombinationTriggerShape => ICombinationTriggerShape.Pack(builder, _o.AsICombinationTriggerShape()).Value, 
			ITriggerShape_Union.ISpotlightTriggerShape => ISpotlightTriggerShape.Pack(builder, _o.AsISpotlightTriggerShape()).Value, 
			_ => 0, 
		};
	}
}
