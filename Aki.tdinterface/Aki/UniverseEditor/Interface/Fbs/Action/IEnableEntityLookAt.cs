using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableEntityLookAt : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Key
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TDefaultLookAtType DefaultLookAtTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TDefaultLookAtType.NONE;
			}
			return (TDefaultLookAtType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICheckFlowLookAt? OverrideLookAtType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ICheckFlowLookAt).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EntityIdsLength
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IEnableEntityLookAt GetRootAsIEnableEntityLookAt(ByteBuffer _bb)
	{
		return GetRootAsIEnableEntityLookAt(_bb, default);
	}

	public static IEnableEntityLookAt GetRootAsIEnableEntityLookAt(ByteBuffer _bb, IEnableEntityLookAt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableEntityLookAt __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetKeyBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetKeyArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public TTable? DefaultLookAtType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ILookAtBubbleEntity DefaultLookAtTypeAsILookAtBubbleEntity()
	{
		return this.DefaultLookAtType<ILookAtBubbleEntity>().Value;
	}

	public ILookAtTarget DefaultLookAtTypeAsILookAtTarget()
	{
		return this.DefaultLookAtType<ILookAtTarget>().Value;
	}

	public int EntityIds(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetEntityIdsArray()
	{
		return __p.__vector_as_array<int>(12);
	}

	public static Offset<IEnableEntityLookAt> CreateIEnableEntityLookAt(FlatBufferBuilder builder, StringOffset KeyOffset = default(StringOffset), TDefaultLookAtType DefaultLookAtType_type = TDefaultLookAtType.NONE, int DefaultLookAtTypeOffset = 0, Offset<ICheckFlowLookAt> OverrideLookAtTypeOffset = default(Offset<ICheckFlowLookAt>), VectorOffset EntityIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddEntityIds(builder, EntityIdsOffset);
		AddOverrideLookAtType(builder, OverrideLookAtTypeOffset);
		AddDefaultLookAtType(builder, DefaultLookAtTypeOffset);
		AddKey(builder, KeyOffset);
		AddDefaultLookAtTypeType(builder, DefaultLookAtType_type);
		return EndIEnableEntityLookAt(builder);
	}

	public static void StartIEnableEntityLookAt(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, keyOffset.Value, 0);
	}

	public static void AddDefaultLookAtTypeType(FlatBufferBuilder builder, TDefaultLookAtType defaultLookAtTypeType)
	{
		builder.AddByte(1, (byte)defaultLookAtTypeType, (byte)0);
	}

	public static void AddDefaultLookAtType(FlatBufferBuilder builder, int defaultLookAtTypeOffset)
	{
		builder.AddOffset(2, defaultLookAtTypeOffset, 0);
	}

	public static void AddOverrideLookAtType(FlatBufferBuilder builder, Offset<ICheckFlowLookAt> overrideLookAtTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, overrideLookAtTypeOffset.Value, 0);
	}

	public static void AddEntityIds(FlatBufferBuilder builder, VectorOffset entityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, entityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IEnableEntityLookAt> EndIEnableEntityLookAt(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableEntityLookAt>(builder.EndTable());
	}

	public IEnableEntityLookAtT UnPack()
	{
		IEnableEntityLookAtT enableEntityLookAtT = new IEnableEntityLookAtT();
		UnPackTo(enableEntityLookAtT);
		return enableEntityLookAtT;
	}

	public void UnPackTo(IEnableEntityLookAtT _o)
	{
		_o.Key = Key;
		_o.DefaultLookAtType = new TDefaultLookAtTypeUnion();
		_o.DefaultLookAtType.Type = DefaultLookAtTypeType;
		switch (DefaultLookAtTypeType)
		{
		case TDefaultLookAtType.ILookAtBubbleEntity:
			_o.DefaultLookAtType.Value = (this.DefaultLookAtType<ILookAtBubbleEntity>().HasValue ? this.DefaultLookAtType<ILookAtBubbleEntity>().Value.UnPack() : null);
			break;
		case TDefaultLookAtType.ILookAtTarget:
			_o.DefaultLookAtType.Value = (this.DefaultLookAtType<ILookAtTarget>().HasValue ? this.DefaultLookAtType<ILookAtTarget>().Value.UnPack() : null);
			break;
		}
		_o.OverrideLookAtType = (OverrideLookAtType.HasValue ? OverrideLookAtType.Value.UnPack() : null);
		_o.EntityIds = new List<int>();
		for (int i = 0; i < EntityIdsLength; i++)
		{
			_o.EntityIds.Add(EntityIds(i));
		}
	}

	public static Offset<IEnableEntityLookAt> Pack(FlatBufferBuilder builder, IEnableEntityLookAtT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset keyOffset = ((_o.Key == null) ? default(StringOffset) : builder.CreateString(_o.Key));
		TDefaultLookAtType defaultLookAtType_type = ((_o.DefaultLookAtType != null) ? _o.DefaultLookAtType.Type : TDefaultLookAtType.NONE);
		int defaultLookAtTypeOffset = ((_o.DefaultLookAtType != null) ? TDefaultLookAtTypeUnion.Pack(builder, _o.DefaultLookAtType) : 0);
		Offset<ICheckFlowLookAt> overrideLookAtTypeOffset = ((_o.OverrideLookAtType == null) ? default(Offset<ICheckFlowLookAt>) : ICheckFlowLookAt.Pack(builder, _o.OverrideLookAtType));
		VectorOffset entityIdsOffset = default;
		if (_o.EntityIds != null)
		{
			int[] data = _o.EntityIds.ToArray();
			entityIdsOffset = CreateEntityIdsVector(builder, data);
		}
		return CreateIEnableEntityLookAt(builder, keyOffset, defaultLookAtType_type, defaultLookAtTypeOffset, overrideLookAtTypeOffset, entityIdsOffset);
	}
}
