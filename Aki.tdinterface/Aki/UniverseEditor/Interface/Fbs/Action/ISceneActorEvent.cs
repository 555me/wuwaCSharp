using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISceneActorEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESceneActorEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESceneActorEventType.PlayMusicPlants;
			}
			return (ESceneActorEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneActorEvent GetRootAsISceneActorEvent(ByteBuffer _bb)
	{
		return GetRootAsISceneActorEvent(_bb, default);
	}

	public static ISceneActorEvent GetRootAsISceneActorEvent(ByteBuffer _bb, ISceneActorEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneActorEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISceneActorEvent> CreateISceneActorEvent(FlatBufferBuilder builder, ESceneActorEventType Type = ESceneActorEventType.PlayMusicPlants)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISceneActorEvent(builder);
	}

	public static void StartISceneActorEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESceneActorEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISceneActorEvent> EndISceneActorEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneActorEvent>(builder.EndTable());
	}

	public ISceneActorEventT UnPack()
	{
		ISceneActorEventT sceneActorEventT = new ISceneActorEventT();
		UnPackTo(sceneActorEventT);
		return sceneActorEventT;
	}

	public void UnPackTo(ISceneActorEventT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISceneActorEvent> Pack(FlatBufferBuilder builder, ISceneActorEventT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISceneActorEvent(builder, _o.Type);
	}
}
