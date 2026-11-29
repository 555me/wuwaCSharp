using Aki.UniverseEditor.Interface.Fbs.Shape;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct ICustomShapeAreaConflictSelector : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAreaConflictSelector Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAreaConflictSelector.Quest;
			}
			return (EAreaConflictSelector)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TAreaConflictCheckTriggerShape ShapeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TAreaConflictCheckTriggerShape.NONE;
			}
			return (TAreaConflictCheckTriggerShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Rotator
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICustomShapeAreaConflictSelector GetRootAsICustomShapeAreaConflictSelector(ByteBuffer _bb)
	{
		return GetRootAsICustomShapeAreaConflictSelector(_bb, default);
	}

	public static ICustomShapeAreaConflictSelector GetRootAsICustomShapeAreaConflictSelector(ByteBuffer _bb, ICustomShapeAreaConflictSelector obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomShapeAreaConflictSelector __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Shape<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBoxTriggerShape ShapeAsAki_UniverseEditor_Interface_Fbs_Shape_IBoxTriggerShape()
	{
		return this.Shape<IBoxTriggerShape>().Value;
	}

	public ICylinderTriggerShape ShapeAsAki_UniverseEditor_Interface_Fbs_Shape_ICylinderTriggerShape()
	{
		return this.Shape<ICylinderTriggerShape>().Value;
	}

	public ISphereTriggerShape ShapeAsAki_UniverseEditor_Interface_Fbs_Shape_ISphereTriggerShape()
	{
		return this.Shape<ISphereTriggerShape>().Value;
	}

	public static Offset<ICustomShapeAreaConflictSelector> CreateICustomShapeAreaConflictSelector(FlatBufferBuilder builder, EAreaConflictSelector Type = EAreaConflictSelector.Quest, TAreaConflictCheckTriggerShape Shape_type = TAreaConflictCheckTriggerShape.NONE, int ShapeOffset = 0, Offset<IVectorInfo> RotatorOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddRotator(builder, RotatorOffset);
		AddShape(builder, ShapeOffset);
		AddShapeType(builder, Shape_type);
		AddType(builder, Type);
		return EndICustomShapeAreaConflictSelector(builder);
	}

	public static void StartICustomShapeAreaConflictSelector(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EAreaConflictSelector type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddShapeType(FlatBufferBuilder builder, TAreaConflictCheckTriggerShape shapeType)
	{
		builder.AddByte(1, (byte)shapeType, (byte)0);
	}

	public static void AddShape(FlatBufferBuilder builder, int shapeOffset)
	{
		builder.AddOffset(2, shapeOffset, 0);
	}

	public static void AddRotator(FlatBufferBuilder builder, Offset<IVectorInfo> rotatorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, rotatorOffset.Value, 0);
	}

	public static Offset<ICustomShapeAreaConflictSelector> EndICustomShapeAreaConflictSelector(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomShapeAreaConflictSelector>(builder.EndTable());
	}

	public ICustomShapeAreaConflictSelectorT UnPack()
	{
		ICustomShapeAreaConflictSelectorT customShapeAreaConflictSelectorT = new ICustomShapeAreaConflictSelectorT();
		UnPackTo(customShapeAreaConflictSelectorT);
		return customShapeAreaConflictSelectorT;
	}

	public void UnPackTo(ICustomShapeAreaConflictSelectorT _o)
	{
		_o.Type = Type;
		_o.Shape = new TAreaConflictCheckTriggerShapeUnion();
		_o.Shape.Type = ShapeType;
		switch (ShapeType)
		{
		case TAreaConflictCheckTriggerShape.Aki_UniverseEditor_Interface_Fbs_Shape_IBoxTriggerShape:
			_o.Shape.Value = (this.Shape<IBoxTriggerShape>().HasValue ? this.Shape<IBoxTriggerShape>().Value.UnPack() : null);
			break;
		case TAreaConflictCheckTriggerShape.Aki_UniverseEditor_Interface_Fbs_Shape_ICylinderTriggerShape:
			_o.Shape.Value = (this.Shape<ICylinderTriggerShape>().HasValue ? this.Shape<ICylinderTriggerShape>().Value.UnPack() : null);
			break;
		case TAreaConflictCheckTriggerShape.Aki_UniverseEditor_Interface_Fbs_Shape_ISphereTriggerShape:
			_o.Shape.Value = (this.Shape<ISphereTriggerShape>().HasValue ? this.Shape<ISphereTriggerShape>().Value.UnPack() : null);
			break;
		}
		_o.Rotator = (Rotator.HasValue ? Rotator.Value.UnPack() : null);
	}

	public static Offset<ICustomShapeAreaConflictSelector> Pack(FlatBufferBuilder builder, ICustomShapeAreaConflictSelectorT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TAreaConflictCheckTriggerShape shape_type = ((_o.Shape != null) ? _o.Shape.Type : TAreaConflictCheckTriggerShape.NONE);
		int shapeOffset = ((_o.Shape != null) ? TAreaConflictCheckTriggerShapeUnion.Pack(builder, _o.Shape) : 0);
		Offset<IVectorInfo> rotatorOffset = ((_o.Rotator == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rotator));
		return CreateICustomShapeAreaConflictSelector(builder, _o.Type, shape_type, shapeOffset, rotatorOffset);
	}
}
