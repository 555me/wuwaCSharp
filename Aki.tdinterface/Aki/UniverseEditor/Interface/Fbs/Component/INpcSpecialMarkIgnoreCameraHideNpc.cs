using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcSpecialMarkIgnoreCameraHideNpc : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpecialNpcMarkType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpecialNpcMarkType.TrafficLight;
			}
			return (ESpecialNpcMarkType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcSpecialMarkIgnoreCameraHideNpc GetRootAsINpcSpecialMarkIgnoreCameraHideNpc(ByteBuffer _bb)
	{
		return GetRootAsINpcSpecialMarkIgnoreCameraHideNpc(_bb, default);
	}

	public static INpcSpecialMarkIgnoreCameraHideNpc GetRootAsINpcSpecialMarkIgnoreCameraHideNpc(ByteBuffer _bb, INpcSpecialMarkIgnoreCameraHideNpc obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcSpecialMarkIgnoreCameraHideNpc __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcSpecialMarkIgnoreCameraHideNpc> CreateINpcSpecialMarkIgnoreCameraHideNpc(FlatBufferBuilder builder, ESpecialNpcMarkType Type = ESpecialNpcMarkType.TrafficLight)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndINpcSpecialMarkIgnoreCameraHideNpc(builder);
	}

	public static void StartINpcSpecialMarkIgnoreCameraHideNpc(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpecialNpcMarkType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<INpcSpecialMarkIgnoreCameraHideNpc> EndINpcSpecialMarkIgnoreCameraHideNpc(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcSpecialMarkIgnoreCameraHideNpc>(builder.EndTable());
	}

	public INpcSpecialMarkIgnoreCameraHideNpcT UnPack()
	{
		INpcSpecialMarkIgnoreCameraHideNpcT npcSpecialMarkIgnoreCameraHideNpcT = new INpcSpecialMarkIgnoreCameraHideNpcT();
		UnPackTo(npcSpecialMarkIgnoreCameraHideNpcT);
		return npcSpecialMarkIgnoreCameraHideNpcT;
	}

	public void UnPackTo(INpcSpecialMarkIgnoreCameraHideNpcT _o)
	{
		_o.Type = Type;
	}

	public static Offset<INpcSpecialMarkIgnoreCameraHideNpc> Pack(FlatBufferBuilder builder, INpcSpecialMarkIgnoreCameraHideNpcT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINpcSpecialMarkIgnoreCameraHideNpc(builder, _o.Type);
	}
}
