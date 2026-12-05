using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IGravityFlipFixedPos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleportType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleportType.FixedPos;
			}
			return (ETeleportType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int GravityAndPosEntityId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGravityFlipFixedPos GetRootAsIGravityFlipFixedPos(ByteBuffer _bb)
	{
		return GetRootAsIGravityFlipFixedPos(_bb, default);
	}

	public static IGravityFlipFixedPos GetRootAsIGravityFlipFixedPos(ByteBuffer _bb, IGravityFlipFixedPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGravityFlipFixedPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGravityFlipFixedPos> CreateIGravityFlipFixedPos(FlatBufferBuilder builder, ETeleportType Type = ETeleportType.FixedPos, int GravityAndPosEntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddGravityAndPosEntityId(builder, GravityAndPosEntityId);
		AddType(builder, Type);
		return EndIGravityFlipFixedPos(builder);
	}

	public static void StartIGravityFlipFixedPos(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleportType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddGravityAndPosEntityId(FlatBufferBuilder builder, int gravityAndPosEntityId)
	{
		builder.AddInt(1, gravityAndPosEntityId, 0);
	}

	public static Offset<IGravityFlipFixedPos> EndIGravityFlipFixedPos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGravityFlipFixedPos>(builder.EndTable());
	}

	public IGravityFlipFixedPosT UnPack()
	{
		IGravityFlipFixedPosT gravityFlipFixedPosT = new IGravityFlipFixedPosT();
		UnPackTo(gravityFlipFixedPosT);
		return gravityFlipFixedPosT;
	}

	public void UnPackTo(IGravityFlipFixedPosT _o)
	{
		_o.Type = Type;
		_o.GravityAndPosEntityId = GravityAndPosEntityId;
	}

	public static Offset<IGravityFlipFixedPos> Pack(FlatBufferBuilder builder, IGravityFlipFixedPosT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGravityFlipFixedPos(builder, _o.Type, _o.GravityAndPosEntityId);
	}
}
