using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class TCombinationTriggerShapeUnion
{
	public TCombinationTriggerShape Type { get; set; }

	public object Value { get; set; }

	public TCombinationTriggerShapeUnion()
	{
		Type = TCombinationTriggerShape.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBoxTriggerShapeT AsIBoxTriggerShape()
	{
		return As<IBoxTriggerShapeT>();
	}

	public static TCombinationTriggerShapeUnion FromIBoxTriggerShape(IBoxTriggerShapeT _iboxtriggershape)
	{
		return new TCombinationTriggerShapeUnion
		{
			Type = TCombinationTriggerShape.IBoxTriggerShape,
			Value = _iboxtriggershape
		};
	}

	public ISphereTriggerShapeT AsISphereTriggerShape()
	{
		return As<ISphereTriggerShapeT>();
	}

	public static TCombinationTriggerShapeUnion FromISphereTriggerShape(ISphereTriggerShapeT _ispheretriggershape)
	{
		return new TCombinationTriggerShapeUnion
		{
			Type = TCombinationTriggerShape.ISphereTriggerShape,
			Value = _ispheretriggershape
		};
	}

	public IHollowSphereTriggerShapeT AsIHollowSphereTriggerShape()
	{
		return As<IHollowSphereTriggerShapeT>();
	}

	public static TCombinationTriggerShapeUnion FromIHollowSphereTriggerShape(IHollowSphereTriggerShapeT _ihollowspheretriggershape)
	{
		return new TCombinationTriggerShapeUnion
		{
			Type = TCombinationTriggerShape.IHollowSphereTriggerShape,
			Value = _ihollowspheretriggershape
		};
	}

	public ICylinderTriggerShapeT AsICylinderTriggerShape()
	{
		return As<ICylinderTriggerShapeT>();
	}

	public static TCombinationTriggerShapeUnion FromICylinderTriggerShape(ICylinderTriggerShapeT _icylindertriggershape)
	{
		return new TCombinationTriggerShapeUnion
		{
			Type = TCombinationTriggerShape.ICylinderTriggerShape,
			Value = _icylindertriggershape
		};
	}

	public IHollowCylinderTriggerShapeT AsIHollowCylinderTriggerShape()
	{
		return As<IHollowCylinderTriggerShapeT>();
	}

	public static TCombinationTriggerShapeUnion FromIHollowCylinderTriggerShape(IHollowCylinderTriggerShapeT _ihollowcylindertriggershape)
	{
		return new TCombinationTriggerShapeUnion
		{
			Type = TCombinationTriggerShape.IHollowCylinderTriggerShape,
			Value = _ihollowcylindertriggershape
		};
	}

	public IConeTriggerShapeT AsIConeTriggerShape()
	{
		return As<IConeTriggerShapeT>();
	}

	public static TCombinationTriggerShapeUnion FromIConeTriggerShape(IConeTriggerShapeT _iconetriggershape)
	{
		return new TCombinationTriggerShapeUnion
		{
			Type = TCombinationTriggerShape.IConeTriggerShape,
			Value = _iconetriggershape
		};
	}

	public IVolumeTriggerShapeT AsIVolumeTriggerShape()
	{
		return As<IVolumeTriggerShapeT>();
	}

	public static TCombinationTriggerShapeUnion FromIVolumeTriggerShape(IVolumeTriggerShapeT _ivolumetriggershape)
	{
		return new TCombinationTriggerShapeUnion
		{
			Type = TCombinationTriggerShape.IVolumeTriggerShape,
			Value = _ivolumetriggershape
		};
	}

	public IActorRefVolumeT AsIActorRefVolume()
	{
		return As<IActorRefVolumeT>();
	}

	public static TCombinationTriggerShapeUnion FromIActorRefVolume(IActorRefVolumeT _iactorrefvolume)
	{
		return new TCombinationTriggerShapeUnion
		{
			Type = TCombinationTriggerShape.IActorRefVolume,
			Value = _iactorrefvolume
		};
	}

	public IActorCollisionTriggerShapeT AsIActorCollisionTriggerShape()
	{
		return As<IActorCollisionTriggerShapeT>();
	}

	public static TCombinationTriggerShapeUnion FromIActorCollisionTriggerShape(IActorCollisionTriggerShapeT _iactorcollisiontriggershape)
	{
		return new TCombinationTriggerShapeUnion
		{
			Type = TCombinationTriggerShape.IActorCollisionTriggerShape,
			Value = _iactorcollisiontriggershape
		};
	}

	public ICombinationTriggerShapeT AsICombinationTriggerShape()
	{
		return As<ICombinationTriggerShapeT>();
	}

	public static TCombinationTriggerShapeUnion FromICombinationTriggerShape(ICombinationTriggerShapeT _icombinationtriggershape)
	{
		return new TCombinationTriggerShapeUnion
		{
			Type = TCombinationTriggerShape.ICombinationTriggerShape,
			Value = _icombinationtriggershape
		};
	}

	public ISpotlightTriggerShapeT AsISpotlightTriggerShape()
	{
		return As<ISpotlightTriggerShapeT>();
	}

	public static TCombinationTriggerShapeUnion FromISpotlightTriggerShape(ISpotlightTriggerShapeT _ispotlighttriggershape)
	{
		return new TCombinationTriggerShapeUnion
		{
			Type = TCombinationTriggerShape.ISpotlightTriggerShape,
			Value = _ispotlighttriggershape
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCombinationTriggerShapeUnion _o)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCombinationTriggerShape.IBoxTriggerShape => IBoxTriggerShape.Pack(builder, _o.AsIBoxTriggerShape()).Value, 
			TCombinationTriggerShape.ISphereTriggerShape => ISphereTriggerShape.Pack(builder, _o.AsISphereTriggerShape()).Value, 
			TCombinationTriggerShape.IHollowSphereTriggerShape => IHollowSphereTriggerShape.Pack(builder, _o.AsIHollowSphereTriggerShape()).Value, 
			TCombinationTriggerShape.ICylinderTriggerShape => ICylinderTriggerShape.Pack(builder, _o.AsICylinderTriggerShape()).Value, 
			TCombinationTriggerShape.IHollowCylinderTriggerShape => IHollowCylinderTriggerShape.Pack(builder, _o.AsIHollowCylinderTriggerShape()).Value, 
			TCombinationTriggerShape.IConeTriggerShape => IConeTriggerShape.Pack(builder, _o.AsIConeTriggerShape()).Value, 
			TCombinationTriggerShape.IVolumeTriggerShape => IVolumeTriggerShape.Pack(builder, _o.AsIVolumeTriggerShape()).Value, 
			TCombinationTriggerShape.IActorRefVolume => IActorRefVolume.Pack(builder, _o.AsIActorRefVolume()).Value, 
			TCombinationTriggerShape.IActorCollisionTriggerShape => IActorCollisionTriggerShape.Pack(builder, _o.AsIActorCollisionTriggerShape()).Value, 
			TCombinationTriggerShape.ICombinationTriggerShape => ICombinationTriggerShape.Pack(builder, _o.AsICombinationTriggerShape()).Value, 
			TCombinationTriggerShape.ISpotlightTriggerShape => ISpotlightTriggerShape.Pack(builder, _o.AsISpotlightTriggerShape()).Value, 
			_ => 0, 
		};
	}
}
