using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeActorTalker : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActorIndex
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Talker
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

	public static IChangeActorTalker GetRootAsIChangeActorTalker(ByteBuffer _bb)
	{
		return GetRootAsIChangeActorTalker(_bb, default);
	}

	public static IChangeActorTalker GetRootAsIChangeActorTalker(ByteBuffer _bb, IChangeActorTalker obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeActorTalker __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IChangeActorTalker> CreateIChangeActorTalker(FlatBufferBuilder builder, int ActorIndex = 0, int Talker = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTalker(builder, Talker);
		AddActorIndex(builder, ActorIndex);
		return EndIChangeActorTalker(builder);
	}

	public static void StartIChangeActorTalker(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddActorIndex(FlatBufferBuilder builder, int actorIndex)
	{
		builder.AddInt(0, actorIndex, 0);
	}

	public static void AddTalker(FlatBufferBuilder builder, int talker)
	{
		builder.AddInt(1, talker, 0);
	}

	public static Offset<IChangeActorTalker> EndIChangeActorTalker(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeActorTalker>(builder.EndTable());
	}

	public IChangeActorTalkerT UnPack()
	{
		IChangeActorTalkerT changeActorTalkerT = new IChangeActorTalkerT();
		UnPackTo(changeActorTalkerT);
		return changeActorTalkerT;
	}

	public void UnPackTo(IChangeActorTalkerT _o)
	{
		_o.ActorIndex = ActorIndex;
		_o.Talker = Talker;
	}

	public static Offset<IChangeActorTalker> Pack(FlatBufferBuilder builder, IChangeActorTalkerT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIChangeActorTalker(builder, _o.ActorIndex, _o.Talker);
	}
}
