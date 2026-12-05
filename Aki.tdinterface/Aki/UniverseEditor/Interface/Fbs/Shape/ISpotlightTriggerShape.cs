using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct ISpotlightTriggerShape : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETriggerShape Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETriggerShape.Box;
			}
			return (ETriggerShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Center
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int HalfAngle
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

	public int Height
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Yaw
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Pitch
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static ISpotlightTriggerShape GetRootAsISpotlightTriggerShape(ByteBuffer _bb)
	{
		return GetRootAsISpotlightTriggerShape(_bb, default);
	}

	public static ISpotlightTriggerShape GetRootAsISpotlightTriggerShape(ByteBuffer _bb, ISpotlightTriggerShape obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpotlightTriggerShape __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISpotlightTriggerShape> CreateISpotlightTriggerShape(FlatBufferBuilder builder, ETriggerShape Type = ETriggerShape.Box, Offset<IVectorInfo> CenterOffset = default(Offset<IVectorInfo>), int HalfAngle = 0, int Height = 0, int Yaw = 0, int Pitch = 0, byte NullMask = 0)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddPitch(builder, Pitch);
		AddYaw(builder, Yaw);
		AddHeight(builder, Height);
		AddHalfAngle(builder, HalfAngle);
		AddCenter(builder, CenterOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndISpotlightTriggerShape(builder);
	}

	public static void StartISpotlightTriggerShape(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, ETriggerShape type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCenter(FlatBufferBuilder builder, Offset<IVectorInfo> centerOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, centerOffset.Value, 0);
	}

	public static void AddHalfAngle(FlatBufferBuilder builder, int halfAngle)
	{
		builder.AddInt(2, halfAngle, 0);
	}

	public static void AddHeight(FlatBufferBuilder builder, int height)
	{
		builder.AddInt(3, height, 0);
	}

	public static void AddYaw(FlatBufferBuilder builder, int yaw)
	{
		builder.AddInt(4, yaw, 0);
	}

	public static void AddPitch(FlatBufferBuilder builder, int pitch)
	{
		builder.AddInt(5, pitch, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ISpotlightTriggerShape> EndISpotlightTriggerShape(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpotlightTriggerShape>(builder.EndTable());
	}

	public ISpotlightTriggerShapeT UnPack()
	{
		ISpotlightTriggerShapeT spotlightTriggerShapeT = new ISpotlightTriggerShapeT();
		UnPackTo(spotlightTriggerShapeT);
		return spotlightTriggerShapeT;
	}

	public void UnPackTo(ISpotlightTriggerShapeT _o)
	{
		_o.Type = Type;
		_o.Center = (Center.HasValue ? Center.Value.UnPack() : null);
		_o.HalfAngle = HalfAngle;
		_o.Height = Height;
		_o.Yaw = Yaw;
		_o.Pitch = Pitch;
		_o.NullMask = NullMask;
	}

	public static Offset<ISpotlightTriggerShape> Pack(FlatBufferBuilder builder, ISpotlightTriggerShapeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> centerOffset = ((_o.Center == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Center));
		return CreateISpotlightTriggerShape(builder, _o.Type, centerOffset, _o.HalfAngle, _o.Height, _o.Yaw, _o.Pitch, _o.NullMask);
	}
}
