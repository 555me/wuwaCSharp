using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGravityDirectionWorldAxis : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGravityDirectionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGravityDirectionType.SelfRotation;
			}
			return (EGravityDirectionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EWorldAxisType WorldAxis
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EWorldAxisType.PositiveX;
			}
			return (EWorldAxisType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGravityDirectionWorldAxis GetRootAsIGravityDirectionWorldAxis(ByteBuffer _bb)
	{
		return GetRootAsIGravityDirectionWorldAxis(_bb, default);
	}

	public static IGravityDirectionWorldAxis GetRootAsIGravityDirectionWorldAxis(ByteBuffer _bb, IGravityDirectionWorldAxis obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGravityDirectionWorldAxis __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGravityDirectionWorldAxis> CreateIGravityDirectionWorldAxis(FlatBufferBuilder builder, EGravityDirectionType Type = EGravityDirectionType.SelfRotation, EWorldAxisType WorldAxis = EWorldAxisType.PositiveX)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddWorldAxis(builder, WorldAxis);
		AddType(builder, Type);
		return EndIGravityDirectionWorldAxis(builder);
	}

	public static void StartIGravityDirectionWorldAxis(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGravityDirectionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddWorldAxis(FlatBufferBuilder builder, EWorldAxisType worldAxis)
	{
		builder.AddByte(1, (byte)worldAxis, (byte)0);
	}

	public static Offset<IGravityDirectionWorldAxis> EndIGravityDirectionWorldAxis(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGravityDirectionWorldAxis>(builder.EndTable());
	}

	public IGravityDirectionWorldAxisT UnPack()
	{
		IGravityDirectionWorldAxisT gravityDirectionWorldAxisT = new IGravityDirectionWorldAxisT();
		UnPackTo(gravityDirectionWorldAxisT);
		return gravityDirectionWorldAxisT;
	}

	public void UnPackTo(IGravityDirectionWorldAxisT _o)
	{
		_o.Type = Type;
		_o.WorldAxis = WorldAxis;
	}

	public static Offset<IGravityDirectionWorldAxis> Pack(FlatBufferBuilder builder, IGravityDirectionWorldAxisT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGravityDirectionWorldAxis(builder, _o.Type, _o.WorldAxis);
	}
}
