using System;
using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetDataLayerTransitions : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IActorRef? VolumeActor
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IActorRef).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string MaterialDataForEnable
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string MaterialDataForDisable
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string VolumeEnterSeq
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string VolumeOutSeq
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetDataLayerTransitions GetRootAsISetDataLayerTransitions(ByteBuffer _bb)
	{
		return GetRootAsISetDataLayerTransitions(_bb, default);
	}

	public static ISetDataLayerTransitions GetRootAsISetDataLayerTransitions(ByteBuffer _bb, ISetDataLayerTransitions obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetDataLayerTransitions __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMaterialDataForEnableBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMaterialDataForEnableArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetMaterialDataForDisableBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetMaterialDataForDisableArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetVolumeEnterSeqBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetVolumeEnterSeqArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetVolumeOutSeqBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetVolumeOutSeqArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<ISetDataLayerTransitions> CreateISetDataLayerTransitions(FlatBufferBuilder builder, Offset<IActorRef> VolumeActorOffset = default(Offset<IActorRef>), StringOffset MaterialDataForEnableOffset = default(StringOffset), StringOffset MaterialDataForDisableOffset = default(StringOffset), StringOffset VolumeEnterSeqOffset = default(StringOffset), StringOffset VolumeOutSeqOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddVolumeOutSeq(builder, VolumeOutSeqOffset);
		AddVolumeEnterSeq(builder, VolumeEnterSeqOffset);
		AddMaterialDataForDisable(builder, MaterialDataForDisableOffset);
		AddMaterialDataForEnable(builder, MaterialDataForEnableOffset);
		AddVolumeActor(builder, VolumeActorOffset);
		return EndISetDataLayerTransitions(builder);
	}

	public static void StartISetDataLayerTransitions(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddVolumeActor(FlatBufferBuilder builder, Offset<IActorRef> volumeActorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, volumeActorOffset.Value, 0);
	}

	public static void AddMaterialDataForEnable(FlatBufferBuilder builder, StringOffset materialDataForEnableOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, materialDataForEnableOffset.Value, 0);
	}

	public static void AddMaterialDataForDisable(FlatBufferBuilder builder, StringOffset materialDataForDisableOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, materialDataForDisableOffset.Value, 0);
	}

	public static void AddVolumeEnterSeq(FlatBufferBuilder builder, StringOffset volumeEnterSeqOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, volumeEnterSeqOffset.Value, 0);
	}

	public static void AddVolumeOutSeq(FlatBufferBuilder builder, StringOffset volumeOutSeqOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, volumeOutSeqOffset.Value, 0);
	}

	public static Offset<ISetDataLayerTransitions> EndISetDataLayerTransitions(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetDataLayerTransitions>(builder.EndTable());
	}

	public ISetDataLayerTransitionsT UnPack()
	{
		ISetDataLayerTransitionsT setDataLayerTransitionsT = new ISetDataLayerTransitionsT();
		UnPackTo(setDataLayerTransitionsT);
		return setDataLayerTransitionsT;
	}

	public void UnPackTo(ISetDataLayerTransitionsT _o)
	{
		_o.VolumeActor = (VolumeActor.HasValue ? VolumeActor.Value.UnPack() : null);
		_o.MaterialDataForEnable = MaterialDataForEnable;
		_o.MaterialDataForDisable = MaterialDataForDisable;
		_o.VolumeEnterSeq = VolumeEnterSeq;
		_o.VolumeOutSeq = VolumeOutSeq;
	}

	public static Offset<ISetDataLayerTransitions> Pack(FlatBufferBuilder builder, ISetDataLayerTransitionsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IActorRef> volumeActorOffset = ((_o.VolumeActor == null) ? default(Offset<IActorRef>) : IActorRef.Pack(builder, _o.VolumeActor));
		StringOffset materialDataForEnableOffset = ((_o.MaterialDataForEnable == null) ? default(StringOffset) : builder.CreateString(_o.MaterialDataForEnable));
		StringOffset materialDataForDisableOffset = ((_o.MaterialDataForDisable == null) ? default(StringOffset) : builder.CreateString(_o.MaterialDataForDisable));
		StringOffset volumeEnterSeqOffset = ((_o.VolumeEnterSeq == null) ? default(StringOffset) : builder.CreateString(_o.VolumeEnterSeq));
		StringOffset volumeOutSeqOffset = ((_o.VolumeOutSeq == null) ? default(StringOffset) : builder.CreateString(_o.VolumeOutSeq));
		return CreateISetDataLayerTransitions(builder, volumeActorOffset, materialDataForEnableOffset, materialDataForDisableOffset, volumeEnterSeqOffset, volumeOutSeqOffset);
	}
}
