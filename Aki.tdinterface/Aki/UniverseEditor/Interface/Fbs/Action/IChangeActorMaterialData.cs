using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeActorMaterialData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EModifyActorMaterialType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EModifyActorMaterialType.ChangeMaterialData;
			}
			return (EModifyActorMaterialType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string MaterialData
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

	public int ActorRefsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChangeActorMaterialData GetRootAsIChangeActorMaterialData(ByteBuffer _bb)
	{
		return GetRootAsIChangeActorMaterialData(_bb, default);
	}

	public static IChangeActorMaterialData GetRootAsIChangeActorMaterialData(ByteBuffer _bb, IChangeActorMaterialData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeActorMaterialData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMaterialDataBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMaterialDataArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public IActorRef? ActorRefs(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IActorRef).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IChangeActorMaterialData> CreateIChangeActorMaterialData(FlatBufferBuilder builder, EModifyActorMaterialType Type = EModifyActorMaterialType.ChangeMaterialData, StringOffset MaterialDataOffset = default(StringOffset), VectorOffset ActorRefsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddActorRefs(builder, ActorRefsOffset);
		AddMaterialData(builder, MaterialDataOffset);
		AddType(builder, Type);
		return EndIChangeActorMaterialData(builder);
	}

	public static void StartIChangeActorMaterialData(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EModifyActorMaterialType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMaterialData(FlatBufferBuilder builder, StringOffset materialDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, materialDataOffset.Value, 0);
	}

	public static void AddActorRefs(FlatBufferBuilder builder, VectorOffset actorRefsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, actorRefsOffset.Value, 0);
	}

	public static VectorOffset CreateActorRefsVector(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActorRefsVectorBlock(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorRefsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorRef>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorRefsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorRef>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActorRefsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IChangeActorMaterialData> EndIChangeActorMaterialData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeActorMaterialData>(builder.EndTable());
	}

	public IChangeActorMaterialDataT UnPack()
	{
		IChangeActorMaterialDataT changeActorMaterialDataT = new IChangeActorMaterialDataT();
		UnPackTo(changeActorMaterialDataT);
		return changeActorMaterialDataT;
	}

	public void UnPackTo(IChangeActorMaterialDataT _o)
	{
		_o.Type = Type;
		_o.MaterialData = MaterialData;
		_o.ActorRefs = new List<IActorRefT>();
		for (int i = 0; i < ActorRefsLength; i++)
		{
			_o.ActorRefs.Add(ActorRefs(i).HasValue ? ActorRefs(i).Value.UnPack() : null);
		}
	}

	public static Offset<IChangeActorMaterialData> Pack(FlatBufferBuilder builder, IChangeActorMaterialDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset materialDataOffset = ((_o.MaterialData == null) ? default(StringOffset) : builder.CreateString(_o.MaterialData));
		VectorOffset actorRefsOffset = default;
		if (_o.ActorRefs != null)
		{
			Offset<IActorRef>[] array = new Offset<IActorRef>[_o.ActorRefs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActorRef.Pack(builder, _o.ActorRefs[i]);
			}
			actorRefsOffset = CreateActorRefsVector(builder, array);
		}
		return CreateIChangeActorMaterialData(builder, _o.Type, materialDataOffset, actorRefsOffset);
	}
}
