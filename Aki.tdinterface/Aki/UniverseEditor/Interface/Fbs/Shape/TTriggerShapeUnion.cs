using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class TTriggerShapeUnion
{
	public TTriggerShape Type { get; set; }

	public object Value { get; set; }

	public TTriggerShapeUnion()
	{
		Type = TTriggerShape.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IActorCollisionTriggerShapeT AsIActorCollisionTriggerShape()
	{
		return As<IActorCollisionTriggerShapeT>();
	}

	public static TTriggerShapeUnion FromIActorCollisionTriggerShape(IActorCollisionTriggerShapeT _iactorcollisiontriggershape)
	{
		return new TTriggerShapeUnion
		{
			Type = TTriggerShape.IActorCollisionTriggerShape,
			Value = _iactorcollisiontriggershape
		};
	}

	public IActorRefVolumeT AsIActorRefVolume()
	{
		return As<IActorRefVolumeT>();
	}

	public static TTriggerShapeUnion FromIActorRefVolume(IActorRefVolumeT _iactorrefvolume)
	{
		return new TTriggerShapeUnion
		{
			Type = TTriggerShape.IActorRefVolume,
			Value = _iactorrefvolume
		};
	}

	public IBoxTriggerShapeT AsIBoxTriggerShape()
	{
		return As<IBoxTriggerShapeT>();
	}

	public static TTriggerShapeUnion FromIBoxTriggerShape(IBoxTriggerShapeT _iboxtriggershape)
	{
		return new TTriggerShapeUnion
		{
			Type = TTriggerShape.IBoxTriggerShape,
			Value = _iboxtriggershape
		};
	}

	public ICombinationTriggerShapeT AsICombinationTriggerShape()
	{
		return As<ICombinationTriggerShapeT>();
	}

	public static TTriggerShapeUnion FromICombinationTriggerShape(ICombinationTriggerShapeT _icombinationtriggershape)
	{
		return new TTriggerShapeUnion
		{
			Type = TTriggerShape.ICombinationTriggerShape,
			Value = _icombinationtriggershape
		};
	}

	public IConeTriggerShapeT AsIConeTriggerShape()
	{
		return As<IConeTriggerShapeT>();
	}

	public static TTriggerShapeUnion FromIConeTriggerShape(IConeTriggerShapeT _iconetriggershape)
	{
		return new TTriggerShapeUnion
		{
			Type = TTriggerShape.IConeTriggerShape,
			Value = _iconetriggershape
		};
	}

	public ICylinderTriggerShapeT AsICylinderTriggerShape()
	{
		return As<ICylinderTriggerShapeT>();
	}

	public static TTriggerShapeUnion FromICylinderTriggerShape(ICylinderTriggerShapeT _icylindertriggershape)
	{
		return new TTriggerShapeUnion
		{
			Type = TTriggerShape.ICylinderTriggerShape,
			Value = _icylindertriggershape
		};
	}

	public IHollowCylinderTriggerShapeT AsIHollowCylinderTriggerShape()
	{
		return As<IHollowCylinderTriggerShapeT>();
	}

	public static TTriggerShapeUnion FromIHollowCylinderTriggerShape(IHollowCylinderTriggerShapeT _ihollowcylindertriggershape)
	{
		return new TTriggerShapeUnion
		{
			Type = TTriggerShape.IHollowCylinderTriggerShape,
			Value = _ihollowcylindertriggershape
		};
	}

	public IHollowSphereTriggerShapeT AsIHollowSphereTriggerShape()
	{
		return As<IHollowSphereTriggerShapeT>();
	}

	public static TTriggerShapeUnion FromIHollowSphereTriggerShape(IHollowSphereTriggerShapeT _ihollowspheretriggershape)
	{
		return new TTriggerShapeUnion
		{
			Type = TTriggerShape.IHollowSphereTriggerShape,
			Value = _ihollowspheretriggershape
		};
	}

	public ISphereTriggerShapeT AsISphereTriggerShape()
	{
		return As<ISphereTriggerShapeT>();
	}

	public static TTriggerShapeUnion FromISphereTriggerShape(ISphereTriggerShapeT _ispheretriggershape)
	{
		return new TTriggerShapeUnion
		{
			Type = TTriggerShape.ISphereTriggerShape,
			Value = _ispheretriggershape
		};
	}

	public ISpotlightTriggerShapeT AsISpotlightTriggerShape()
	{
		return As<ISpotlightTriggerShapeT>();
	}

	public static TTriggerShapeUnion FromISpotlightTriggerShape(ISpotlightTriggerShapeT _ispotlighttriggershape)
	{
		return new TTriggerShapeUnion
		{
			Type = TTriggerShape.ISpotlightTriggerShape,
			Value = _ispotlighttriggershape
		};
	}

	public IVolumeTriggerShapeT AsIVolumeTriggerShape()
	{
		return As<IVolumeTriggerShapeT>();
	}

	public static TTriggerShapeUnion FromIVolumeTriggerShape(IVolumeTriggerShapeT _ivolumetriggershape)
	{
		return new TTriggerShapeUnion
		{
			Type = TTriggerShape.IVolumeTriggerShape,
			Value = _ivolumetriggershape
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTriggerShapeUnion _o)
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
			TTriggerShape.IActorCollisionTriggerShape => IActorCollisionTriggerShape.Pack(builder, _o.AsIActorCollisionTriggerShape()).Value, 
			TTriggerShape.IActorRefVolume => IActorRefVolume.Pack(builder, _o.AsIActorRefVolume()).Value, 
			TTriggerShape.IBoxTriggerShape => IBoxTriggerShape.Pack(builder, _o.AsIBoxTriggerShape()).Value, 
			TTriggerShape.ICombinationTriggerShape => ICombinationTriggerShape.Pack(builder, _o.AsICombinationTriggerShape()).Value, 
			TTriggerShape.IConeTriggerShape => IConeTriggerShape.Pack(builder, _o.AsIConeTriggerShape()).Value, 
			TTriggerShape.ICylinderTriggerShape => ICylinderTriggerShape.Pack(builder, _o.AsICylinderTriggerShape()).Value, 
			TTriggerShape.IHollowCylinderTriggerShape => IHollowCylinderTriggerShape.Pack(builder, _o.AsIHollowCylinderTriggerShape()).Value, 
			TTriggerShape.IHollowSphereTriggerShape => IHollowSphereTriggerShape.Pack(builder, _o.AsIHollowSphereTriggerShape()).Value, 
			TTriggerShape.ISphereTriggerShape => ISphereTriggerShape.Pack(builder, _o.AsISphereTriggerShape()).Value, 
			TTriggerShape.ISpotlightTriggerShape => ISpotlightTriggerShape.Pack(builder, _o.AsISpotlightTriggerShape()).Value, 
			TTriggerShape.IVolumeTriggerShape => IVolumeTriggerShape.Pack(builder, _o.AsIVolumeTriggerShape()).Value, 
			_ => 0, 
		};
	}
}
