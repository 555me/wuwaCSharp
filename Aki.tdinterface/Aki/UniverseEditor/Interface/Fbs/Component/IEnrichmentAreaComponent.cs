using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEnrichmentAreaComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EEnrichmentAreaType EnrichmentAreaType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EEnrichmentAreaType.BigWorld;
			}
			return (EEnrichmentAreaType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RefEntityIdsLength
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

	public int FogIdsLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnrichmentAreaComponent GetRootAsIEnrichmentAreaComponent(ByteBuffer _bb)
	{
		return GetRootAsIEnrichmentAreaComponent(_bb, default);
	}

	public static IEnrichmentAreaComponent GetRootAsIEnrichmentAreaComponent(ByteBuffer _bb, IEnrichmentAreaComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnrichmentAreaComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RefEntityIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRefEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetRefEntityIdsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public int FogIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFogIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetFogIdsArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public static Offset<IEnrichmentAreaComponent> CreateIEnrichmentAreaComponent(FlatBufferBuilder builder, bool Disabled = false, EEnrichmentAreaType EnrichmentAreaType = EEnrichmentAreaType.BigWorld, VectorOffset RefEntityIdsOffset = default(VectorOffset), VectorOffset FogIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddFogIds(builder, FogIdsOffset);
		AddRefEntityIds(builder, RefEntityIdsOffset);
		AddNullMask(builder, NullMask);
		AddEnrichmentAreaType(builder, EnrichmentAreaType);
		AddDisabled(builder, Disabled);
		return EndIEnrichmentAreaComponent(builder);
	}

	public static void StartIEnrichmentAreaComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddEnrichmentAreaType(FlatBufferBuilder builder, EEnrichmentAreaType enrichmentAreaType)
	{
		builder.AddByte(1, (byte)enrichmentAreaType, (byte)0);
	}

	public static void AddRefEntityIds(FlatBufferBuilder builder, VectorOffset refEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, refEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateRefEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRefEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRefEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRefEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRefEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFogIds(FlatBufferBuilder builder, VectorOffset fogIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, fogIdsOffset.Value, 0);
	}

	public static VectorOffset CreateFogIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFogIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFogIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFogIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFogIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IEnrichmentAreaComponent> EndIEnrichmentAreaComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnrichmentAreaComponent>(builder.EndTable());
	}

	public IEnrichmentAreaComponentT UnPack()
	{
		IEnrichmentAreaComponentT enrichmentAreaComponentT = new IEnrichmentAreaComponentT();
		UnPackTo(enrichmentAreaComponentT);
		return enrichmentAreaComponentT;
	}

	public void UnPackTo(IEnrichmentAreaComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.EnrichmentAreaType = EnrichmentAreaType;
		_o.RefEntityIds = new List<int>();
		for (int i = 0; i < RefEntityIdsLength; i++)
		{
			_o.RefEntityIds.Add(RefEntityIds(i));
		}
		_o.FogIds = new List<int>();
		for (int j = 0; j < FogIdsLength; j++)
		{
			_o.FogIds.Add(FogIds(j));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IEnrichmentAreaComponent> Pack(FlatBufferBuilder builder, IEnrichmentAreaComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset refEntityIdsOffset = default;
		if (_o.RefEntityIds != null)
		{
			int[] data = _o.RefEntityIds.ToArray();
			refEntityIdsOffset = CreateRefEntityIdsVector(builder, data);
		}
		VectorOffset fogIdsOffset = default;
		if (_o.FogIds != null)
		{
			int[] data2 = _o.FogIds.ToArray();
			fogIdsOffset = CreateFogIdsVector(builder, data2);
		}
		return CreateIEnrichmentAreaComponent(builder, _o.Disabled, _o.EnrichmentAreaType, refEntityIdsOffset, fogIdsOffset, _o.NullMask);
	}
}
