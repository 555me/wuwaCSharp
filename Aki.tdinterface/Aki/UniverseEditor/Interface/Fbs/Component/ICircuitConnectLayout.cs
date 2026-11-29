using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICircuitConnectLayout : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TCircuitConnectLayoutType ElementTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TCircuitConnectLayoutType.NONE;
			}
			return (TCircuitConnectLayoutType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Position
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? Rotation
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

	public static ICircuitConnectLayout GetRootAsICircuitConnectLayout(ByteBuffer _bb)
	{
		return GetRootAsICircuitConnectLayout(_bb, default);
	}

	public static ICircuitConnectLayout GetRootAsICircuitConnectLayout(ByteBuffer _bb, ICircuitConnectLayout obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICircuitConnectLayout __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ElementType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICircuitConnectCurveLayout ElementTypeAsICircuitConnectCurveLayout()
	{
		return this.ElementType<ICircuitConnectCurveLayout>().Value;
	}

	public ICircuitConnectOutputPortLayout ElementTypeAsICircuitConnectOutputPortLayout()
	{
		return this.ElementType<ICircuitConnectOutputPortLayout>().Value;
	}

	public ICircuitConnectPowerPortLayout ElementTypeAsICircuitConnectPowerPortLayout()
	{
		return this.ElementType<ICircuitConnectPowerPortLayout>().Value;
	}

	public ICircuitConnectStraightLayout ElementTypeAsICircuitConnectStraightLayout()
	{
		return this.ElementType<ICircuitConnectStraightLayout>().Value;
	}

	public static Offset<ICircuitConnectLayout> CreateICircuitConnectLayout(FlatBufferBuilder builder, TCircuitConnectLayoutType ElementType_type = TCircuitConnectLayoutType.NONE, int ElementTypeOffset = 0, Offset<IVectorInfo> PositionOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RotationOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddRotation(builder, RotationOffset);
		AddPosition(builder, PositionOffset);
		AddElementType(builder, ElementTypeOffset);
		AddElementTypeType(builder, ElementType_type);
		return EndICircuitConnectLayout(builder);
	}

	public static void StartICircuitConnectLayout(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddElementTypeType(FlatBufferBuilder builder, TCircuitConnectLayoutType elementTypeType)
	{
		builder.AddByte(0, (byte)elementTypeType, (byte)0);
	}

	public static void AddElementType(FlatBufferBuilder builder, int elementTypeOffset)
	{
		builder.AddOffset(1, elementTypeOffset, 0);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IVectorInfo> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, positionOffset.Value, 0);
	}

	public static void AddRotation(FlatBufferBuilder builder, Offset<IVectorInfo> rotationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, rotationOffset.Value, 0);
	}

	public static Offset<ICircuitConnectLayout> EndICircuitConnectLayout(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICircuitConnectLayout>(builder.EndTable());
	}

	public ICircuitConnectLayoutT UnPack()
	{
		ICircuitConnectLayoutT circuitConnectLayoutT = new ICircuitConnectLayoutT();
		UnPackTo(circuitConnectLayoutT);
		return circuitConnectLayoutT;
	}

	public void UnPackTo(ICircuitConnectLayoutT _o)
	{
		_o.ElementType = new TCircuitConnectLayoutTypeUnion();
		_o.ElementType.Type = ElementTypeType;
		switch (ElementTypeType)
		{
		case TCircuitConnectLayoutType.ICircuitConnectCurveLayout:
			_o.ElementType.Value = (this.ElementType<ICircuitConnectCurveLayout>().HasValue ? this.ElementType<ICircuitConnectCurveLayout>().Value.UnPack() : null);
			break;
		case TCircuitConnectLayoutType.ICircuitConnectOutputPortLayout:
			_o.ElementType.Value = (this.ElementType<ICircuitConnectOutputPortLayout>().HasValue ? this.ElementType<ICircuitConnectOutputPortLayout>().Value.UnPack() : null);
			break;
		case TCircuitConnectLayoutType.ICircuitConnectPowerPortLayout:
			_o.ElementType.Value = (this.ElementType<ICircuitConnectPowerPortLayout>().HasValue ? this.ElementType<ICircuitConnectPowerPortLayout>().Value.UnPack() : null);
			break;
		case TCircuitConnectLayoutType.ICircuitConnectStraightLayout:
			_o.ElementType.Value = (this.ElementType<ICircuitConnectStraightLayout>().HasValue ? this.ElementType<ICircuitConnectStraightLayout>().Value.UnPack() : null);
			break;
		}
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
		_o.Rotation = (Rotation.HasValue ? Rotation.Value.UnPack() : null);
	}

	public static Offset<ICircuitConnectLayout> Pack(FlatBufferBuilder builder, ICircuitConnectLayoutT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TCircuitConnectLayoutType elementType_type = ((_o.ElementType != null) ? _o.ElementType.Type : TCircuitConnectLayoutType.NONE);
		int elementTypeOffset = ((_o.ElementType != null) ? TCircuitConnectLayoutTypeUnion.Pack(builder, _o.ElementType) : 0);
		Offset<IVectorInfo> positionOffset = ((_o.Position == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Position));
		Offset<IVectorInfo> rotationOffset = ((_o.Rotation == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rotation));
		return CreateICircuitConnectLayout(builder, elementType_type, elementTypeOffset, positionOffset, rotationOffset);
	}
}
