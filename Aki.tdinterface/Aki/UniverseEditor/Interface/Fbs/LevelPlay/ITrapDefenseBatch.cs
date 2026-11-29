using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ITrapDefenseBatch : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int IdsLength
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

	public int RepeatTimes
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

	public static ITrapDefenseBatch GetRootAsITrapDefenseBatch(ByteBuffer _bb)
	{
		return GetRootAsITrapDefenseBatch(_bb, default);
	}

	public static ITrapDefenseBatch GetRootAsITrapDefenseBatch(ByteBuffer _bb, ITrapDefenseBatch obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefenseBatch __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Ids(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetIdsBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetIdsArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public static Offset<ITrapDefenseBatch> CreateITrapDefenseBatch(FlatBufferBuilder builder, VectorOffset IdsOffset = default(VectorOffset), int RepeatTimes = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRepeatTimes(builder, RepeatTimes);
		AddIds(builder, IdsOffset);
		return EndITrapDefenseBatch(builder);
	}

	public static void StartITrapDefenseBatch(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddIds(FlatBufferBuilder builder, VectorOffset idsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, idsOffset.Value, 0);
	}

	public static VectorOffset CreateIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRepeatTimes(FlatBufferBuilder builder, int repeatTimes)
	{
		builder.AddInt(1, repeatTimes, 0);
	}

	public static Offset<ITrapDefenseBatch> EndITrapDefenseBatch(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrapDefenseBatch>(builder.EndTable());
	}

	public ITrapDefenseBatchT UnPack()
	{
		ITrapDefenseBatchT trapDefenseBatchT = new ITrapDefenseBatchT();
		UnPackTo(trapDefenseBatchT);
		return trapDefenseBatchT;
	}

	public void UnPackTo(ITrapDefenseBatchT _o)
	{
		_o.Ids = new List<int>();
		for (int i = 0; i < IdsLength; i++)
		{
			_o.Ids.Add(Ids(i));
		}
		_o.RepeatTimes = RepeatTimes;
	}

	public static Offset<ITrapDefenseBatch> Pack(FlatBufferBuilder builder, ITrapDefenseBatchT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset idsOffset = default;
		if (_o.Ids != null)
		{
			int[] data = _o.Ids.ToArray();
			idsOffset = CreateIdsVector(builder, data);
		}
		return CreateITrapDefenseBatch(builder, idsOffset, _o.RepeatTimes);
	}
}
