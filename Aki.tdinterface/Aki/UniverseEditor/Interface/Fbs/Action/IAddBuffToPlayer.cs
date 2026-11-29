using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAddBuffToPlayer : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int BuffIdsLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PersistOnDestroyBuffIdsLength
	{
		get
		{
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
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

	public static IAddBuffToPlayer GetRootAsIAddBuffToPlayer(ByteBuffer _bb)
	{
		return GetRootAsIAddBuffToPlayer(_bb, default);
	}

	public static IAddBuffToPlayer GetRootAsIAddBuffToPlayer(ByteBuffer _bb, IAddBuffToPlayer obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAddBuffToPlayer __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long BuffIds(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetBuffIdsBytes()
	{
		return __p.__vector_as_span<long>(4, 8);
	}

	public long[] GetBuffIdsArray()
	{
		return __p.__vector_as_array<long>(4);
	}

	public long PersistOnDestroyBuffIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetPersistOnDestroyBuffIdsBytes()
	{
		return __p.__vector_as_span<long>(6, 8);
	}

	public long[] GetPersistOnDestroyBuffIdsArray()
	{
		return __p.__vector_as_array<long>(6);
	}

	public static Offset<IAddBuffToPlayer> CreateIAddBuffToPlayer(FlatBufferBuilder builder, VectorOffset BuffIdsOffset = default(VectorOffset), VectorOffset PersistOnDestroyBuffIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPersistOnDestroyBuffIds(builder, PersistOnDestroyBuffIdsOffset);
		AddBuffIds(builder, BuffIdsOffset);
		AddNullMask(builder, NullMask);
		return EndIAddBuffToPlayer(builder);
	}

	public static void StartIAddBuffToPlayer(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddBuffIds(FlatBufferBuilder builder, VectorOffset buffIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, buffIdsOffset.Value, 0);
	}

	public static VectorOffset CreateBuffIdsVector(FlatBufferBuilder builder, long[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddLong(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffIdsVectorBlock(FlatBufferBuilder builder, long[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<long> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Count, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<long>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBuffIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(8, numElems, 8);
	}

	public static void AddPersistOnDestroyBuffIds(FlatBufferBuilder builder, VectorOffset persistOnDestroyBuffIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, persistOnDestroyBuffIdsOffset.Value, 0);
	}

	public static VectorOffset CreatePersistOnDestroyBuffIdsVector(FlatBufferBuilder builder, long[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddLong(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePersistOnDestroyBuffIdsVectorBlock(FlatBufferBuilder builder, long[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePersistOnDestroyBuffIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<long> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Count, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePersistOnDestroyBuffIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<long>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPersistOnDestroyBuffIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(8, numElems, 8);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IAddBuffToPlayer> EndIAddBuffToPlayer(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAddBuffToPlayer>(builder.EndTable());
	}

	public IAddBuffToPlayerT UnPack()
	{
		IAddBuffToPlayerT addBuffToPlayerT = new IAddBuffToPlayerT();
		UnPackTo(addBuffToPlayerT);
		return addBuffToPlayerT;
	}

	public void UnPackTo(IAddBuffToPlayerT _o)
	{
		_o.BuffIds = new List<long>();
		for (int i = 0; i < BuffIdsLength; i++)
		{
			_o.BuffIds.Add(BuffIds(i));
		}
		_o.PersistOnDestroyBuffIds = new List<long>();
		for (int j = 0; j < PersistOnDestroyBuffIdsLength; j++)
		{
			_o.PersistOnDestroyBuffIds.Add(PersistOnDestroyBuffIds(j));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IAddBuffToPlayer> Pack(FlatBufferBuilder builder, IAddBuffToPlayerT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset buffIdsOffset = default;
		if (_o.BuffIds != null)
		{
			long[] data = _o.BuffIds.ToArray();
			buffIdsOffset = CreateBuffIdsVector(builder, data);
		}
		VectorOffset persistOnDestroyBuffIdsOffset = default;
		if (_o.PersistOnDestroyBuffIds != null)
		{
			long[] data2 = _o.PersistOnDestroyBuffIds.ToArray();
			persistOnDestroyBuffIdsOffset = CreatePersistOnDestroyBuffIdsVector(builder, data2);
		}
		return CreateIAddBuffToPlayer(builder, buffIdsOffset, persistOnDestroyBuffIdsOffset, _o.NullMask);
	}
}
