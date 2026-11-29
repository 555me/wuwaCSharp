using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConveyorBeltState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EntityState
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TConveyorBeltFieldType FieldTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TConveyorBeltFieldType.NONE;
			}
			return (TConveyorBeltFieldType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IFixSpeed? MoveType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IFixSpeed).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConveyorBeltState GetRootAsIConveyorBeltState(ByteBuffer _bb)
	{
		return GetRootAsIConveyorBeltState(_bb, default);
	}

	public static IConveyorBeltState GetRootAsIConveyorBeltState(ByteBuffer _bb, IConveyorBeltState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConveyorBeltState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEntityStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetEntityStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public TTable? FieldType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDirectionalField FieldTypeAsIDirectionalField()
	{
		return this.FieldType<IDirectionalField>().Value;
	}

	public IPointField FieldTypeAsIPointField()
	{
		return this.FieldType<IPointField>().Value;
	}

	public static Offset<IConveyorBeltState> CreateIConveyorBeltState(FlatBufferBuilder builder, StringOffset EntityStateOffset = default(StringOffset), TConveyorBeltFieldType FieldType_type = TConveyorBeltFieldType.NONE, int FieldTypeOffset = 0, Offset<IFixSpeed> MoveTypeOffset = default(Offset<IFixSpeed>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMoveType(builder, MoveTypeOffset);
		AddFieldType(builder, FieldTypeOffset);
		AddEntityState(builder, EntityStateOffset);
		AddFieldTypeType(builder, FieldType_type);
		return EndIConveyorBeltState(builder);
	}

	public static void StartIConveyorBeltState(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddEntityState(FlatBufferBuilder builder, StringOffset entityStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, entityStateOffset.Value, 0);
	}

	public static void AddFieldTypeType(FlatBufferBuilder builder, TConveyorBeltFieldType fieldTypeType)
	{
		builder.AddByte(1, (byte)fieldTypeType, (byte)0);
	}

	public static void AddFieldType(FlatBufferBuilder builder, int fieldTypeOffset)
	{
		builder.AddOffset(2, fieldTypeOffset, 0);
	}

	public static void AddMoveType(FlatBufferBuilder builder, Offset<IFixSpeed> moveTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, moveTypeOffset.Value, 0);
	}

	public static Offset<IConveyorBeltState> EndIConveyorBeltState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConveyorBeltState>(builder.EndTable());
	}

	public IConveyorBeltStateT UnPack()
	{
		IConveyorBeltStateT conveyorBeltStateT = new IConveyorBeltStateT();
		UnPackTo(conveyorBeltStateT);
		return conveyorBeltStateT;
	}

	public void UnPackTo(IConveyorBeltStateT _o)
	{
		_o.EntityState = EntityState;
		_o.FieldType = new TConveyorBeltFieldTypeUnion();
		_o.FieldType.Type = FieldTypeType;
		switch (FieldTypeType)
		{
		case TConveyorBeltFieldType.IDirectionalField:
			_o.FieldType.Value = (this.FieldType<IDirectionalField>().HasValue ? this.FieldType<IDirectionalField>().Value.UnPack() : null);
			break;
		case TConveyorBeltFieldType.IPointField:
			_o.FieldType.Value = (this.FieldType<IPointField>().HasValue ? this.FieldType<IPointField>().Value.UnPack() : null);
			break;
		}
		_o.MoveType = (MoveType.HasValue ? MoveType.Value.UnPack() : null);
	}

	public static Offset<IConveyorBeltState> Pack(FlatBufferBuilder builder, IConveyorBeltStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset entityStateOffset = ((_o.EntityState == null) ? default(StringOffset) : builder.CreateString(_o.EntityState));
		TConveyorBeltFieldType fieldType_type = ((_o.FieldType != null) ? _o.FieldType.Type : TConveyorBeltFieldType.NONE);
		int fieldTypeOffset = ((_o.FieldType != null) ? TConveyorBeltFieldTypeUnion.Pack(builder, _o.FieldType) : 0);
		Offset<IFixSpeed> moveTypeOffset = ((_o.MoveType == null) ? default(Offset<IFixSpeed>) : IFixSpeed.Pack(builder, _o.MoveType));
		return CreateIConveyorBeltState(builder, entityStateOffset, fieldType_type, fieldTypeOffset, moveTypeOffset);
	}
}
