using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorTurnToData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EActorTurnToMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EActorTurnToMode.Talker;
			}
			return (EActorTurnToMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IActorTurnToData GetRootAsIActorTurnToData(ByteBuffer _bb)
	{
		return GetRootAsIActorTurnToData(_bb, default);
	}

	public static IActorTurnToData GetRootAsIActorTurnToData(ByteBuffer _bb, IActorTurnToData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorTurnToData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActorTurnToData> CreateIActorTurnToData(FlatBufferBuilder builder, EActorTurnToMode Type = EActorTurnToMode.Talker)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIActorTurnToData(builder);
	}

	public static void StartIActorTurnToData(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EActorTurnToMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IActorTurnToData> EndIActorTurnToData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorTurnToData>(builder.EndTable());
	}

	public IActorTurnToDataT UnPack()
	{
		IActorTurnToDataT actorTurnToDataT = new IActorTurnToDataT();
		UnPackTo(actorTurnToDataT);
		return actorTurnToDataT;
	}

	public void UnPackTo(IActorTurnToDataT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IActorTurnToData> Pack(FlatBufferBuilder builder, IActorTurnToDataT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIActorTurnToData(builder, _o.Type);
	}
}
