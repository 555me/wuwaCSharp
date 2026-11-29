using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISceneActorProjection3dTo2dEvent : IFlatbufferObject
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

	public IActorRef? BpActor
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IActorRef).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IActorRef? PPVolume
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IActorRef).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneActorProjection3dTo2dEvent GetRootAsISceneActorProjection3dTo2dEvent(ByteBuffer _bb)
	{
		return GetRootAsISceneActorProjection3dTo2dEvent(_bb, default);
	}

	public static ISceneActorProjection3dTo2dEvent GetRootAsISceneActorProjection3dTo2dEvent(ByteBuffer _bb, ISceneActorProjection3dTo2dEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneActorProjection3dTo2dEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISceneActorProjection3dTo2dEvent> CreateISceneActorProjection3dTo2dEvent(FlatBufferBuilder builder, ESceneActorEventType Type = ESceneActorEventType.PlayMusicPlants, Offset<IActorRef> BpActorOffset = default(Offset<IActorRef>), Offset<IActorRef> PPVolumeOffset = default(Offset<IActorRef>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPPVolume(builder, PPVolumeOffset);
		AddBpActor(builder, BpActorOffset);
		AddType(builder, Type);
		return EndISceneActorProjection3dTo2dEvent(builder);
	}

	public static void StartISceneActorProjection3dTo2dEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESceneActorEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBpActor(FlatBufferBuilder builder, Offset<IActorRef> bpActorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, bpActorOffset.Value, 0);
	}

	public static void AddPPVolume(FlatBufferBuilder builder, Offset<IActorRef> pPVolumeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, pPVolumeOffset.Value, 0);
	}

	public static Offset<ISceneActorProjection3dTo2dEvent> EndISceneActorProjection3dTo2dEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneActorProjection3dTo2dEvent>(builder.EndTable());
	}

	public ISceneActorProjection3dTo2dEventT UnPack()
	{
		ISceneActorProjection3dTo2dEventT sceneActorProjection3dTo2dEventT = new ISceneActorProjection3dTo2dEventT();
		UnPackTo(sceneActorProjection3dTo2dEventT);
		return sceneActorProjection3dTo2dEventT;
	}

	public void UnPackTo(ISceneActorProjection3dTo2dEventT _o)
	{
		_o.Type = Type;
		_o.BpActor = (BpActor.HasValue ? BpActor.Value.UnPack() : null);
		_o.PPVolume = (PPVolume.HasValue ? PPVolume.Value.UnPack() : null);
	}

	public static Offset<ISceneActorProjection3dTo2dEvent> Pack(FlatBufferBuilder builder, ISceneActorProjection3dTo2dEventT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IActorRef> bpActorOffset = ((_o.BpActor == null) ? default(Offset<IActorRef>) : IActorRef.Pack(builder, _o.BpActor));
		Offset<IActorRef> pPVolumeOffset = ((_o.PPVolume == null) ? default(Offset<IActorRef>) : IActorRef.Pack(builder, _o.PPVolume));
		return CreateISceneActorProjection3dTo2dEvent(builder, _o.Type, bpActorOffset, pPVolumeOffset);
	}
}
