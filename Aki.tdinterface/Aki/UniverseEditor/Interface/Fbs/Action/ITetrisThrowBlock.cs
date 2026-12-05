using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITetrisThrowBlock : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ShapeName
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

	public int PosIndex
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HeightIndex
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ETetrisRotation Rotation
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ETetrisRotation.Origin;
			}
			return (ETetrisRotation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsDelayFall
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int FallSpeed
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FallAcceleration
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITetrisThrowBlock GetRootAsITetrisThrowBlock(ByteBuffer _bb)
	{
		return GetRootAsITetrisThrowBlock(_bb, default);
	}

	public static ITetrisThrowBlock GetRootAsITetrisThrowBlock(ByteBuffer _bb, ITetrisThrowBlock obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITetrisThrowBlock __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetShapeNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetShapeNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ITetrisThrowBlock> CreateITetrisThrowBlock(FlatBufferBuilder builder, StringOffset ShapeNameOffset = default(StringOffset), int PosIndex = 0, int HeightIndex = 0, ETetrisRotation Rotation = ETetrisRotation.Origin, bool IsDelayFall = false, int FallSpeed = 0, int FallAcceleration = 0, byte NullMask = 0)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddFallAcceleration(builder, FallAcceleration);
		AddFallSpeed(builder, FallSpeed);
		AddHeightIndex(builder, HeightIndex);
		AddPosIndex(builder, PosIndex);
		AddShapeName(builder, ShapeNameOffset);
		AddNullMask(builder, NullMask);
		AddIsDelayFall(builder, IsDelayFall);
		AddRotation(builder, Rotation);
		return EndITetrisThrowBlock(builder);
	}

	public static void StartITetrisThrowBlock(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddShapeName(FlatBufferBuilder builder, StringOffset shapeNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, shapeNameOffset.Value, 0);
	}

	public static void AddPosIndex(FlatBufferBuilder builder, int posIndex)
	{
		builder.AddInt(1, posIndex, 0);
	}

	public static void AddHeightIndex(FlatBufferBuilder builder, int heightIndex)
	{
		builder.AddInt(2, heightIndex, 0);
	}

	public static void AddRotation(FlatBufferBuilder builder, ETetrisRotation rotation)
	{
		builder.AddByte(3, (byte)rotation, (byte)0);
	}

	public static void AddIsDelayFall(FlatBufferBuilder builder, bool isDelayFall)
	{
		builder.AddBool(4, isDelayFall, false);
	}

	public static void AddFallSpeed(FlatBufferBuilder builder, int fallSpeed)
	{
		builder.AddInt(5, fallSpeed, 0);
	}

	public static void AddFallAcceleration(FlatBufferBuilder builder, int fallAcceleration)
	{
		builder.AddInt(6, fallAcceleration, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<ITetrisThrowBlock> EndITetrisThrowBlock(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITetrisThrowBlock>(builder.EndTable());
	}

	public ITetrisThrowBlockT UnPack()
	{
		ITetrisThrowBlockT tetrisThrowBlockT = new ITetrisThrowBlockT();
		UnPackTo(tetrisThrowBlockT);
		return tetrisThrowBlockT;
	}

	public void UnPackTo(ITetrisThrowBlockT _o)
	{
		_o.ShapeName = ShapeName;
		_o.PosIndex = PosIndex;
		_o.HeightIndex = HeightIndex;
		_o.Rotation = Rotation;
		_o.IsDelayFall = IsDelayFall;
		_o.FallSpeed = FallSpeed;
		_o.FallAcceleration = FallAcceleration;
		_o.NullMask = NullMask;
	}

	public static Offset<ITetrisThrowBlock> Pack(FlatBufferBuilder builder, ITetrisThrowBlockT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset shapeNameOffset = ((_o.ShapeName == null) ? default(StringOffset) : builder.CreateString(_o.ShapeName));
		return CreateITetrisThrowBlock(builder, shapeNameOffset, _o.PosIndex, _o.HeightIndex, _o.Rotation, _o.IsDelayFall, _o.FallSpeed, _o.FallAcceleration, _o.NullMask);
	}
}
