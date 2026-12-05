using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorLookAtData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EActorLookAtMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EActorLookAtMode.Talker;
			}
			return (EActorLookAtMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IActorLookAtData GetRootAsIActorLookAtData(ByteBuffer _bb)
	{
		return GetRootAsIActorLookAtData(_bb, default);
	}

	public static IActorLookAtData GetRootAsIActorLookAtData(ByteBuffer _bb, IActorLookAtData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorLookAtData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActorLookAtData> CreateIActorLookAtData(FlatBufferBuilder builder, EActorLookAtMode Type = EActorLookAtMode.Talker)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIActorLookAtData(builder);
	}

	public static void StartIActorLookAtData(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EActorLookAtMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IActorLookAtData> EndIActorLookAtData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorLookAtData>(builder.EndTable());
	}

	public IActorLookAtDataT UnPack()
	{
		IActorLookAtDataT actorLookAtDataT = new IActorLookAtDataT();
		UnPackTo(actorLookAtDataT);
		return actorLookAtDataT;
	}

	public void UnPackTo(IActorLookAtDataT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IActorLookAtData> Pack(FlatBufferBuilder builder, IActorLookAtDataT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIActorLookAtData(builder, _o.Type);
	}
}
