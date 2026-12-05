using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IMonsterMergedHpBarSettings : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int DisplayBuffIdsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IMonsterMergedHpBarSettings GetRootAsIMonsterMergedHpBarSettings(ByteBuffer _bb)
	{
		return GetRootAsIMonsterMergedHpBarSettings(_bb, default);
	}

	public static IMonsterMergedHpBarSettings GetRootAsIMonsterMergedHpBarSettings(ByteBuffer _bb, IMonsterMergedHpBarSettings obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterMergedHpBarSettings __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long DisplayBuffIds(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetDisplayBuffIdsBytes()
	{
		return __p.__vector_as_span<long>(4, 8);
	}

	public long[] GetDisplayBuffIdsArray()
	{
		return __p.__vector_as_array<long>(4);
	}

	public static Offset<IMonsterMergedHpBarSettings> CreateIMonsterMergedHpBarSettings(FlatBufferBuilder builder, VectorOffset DisplayBuffIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDisplayBuffIds(builder, DisplayBuffIdsOffset);
		AddNullMask(builder, NullMask);
		return EndIMonsterMergedHpBarSettings(builder);
	}

	public static void StartIMonsterMergedHpBarSettings(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddDisplayBuffIds(FlatBufferBuilder builder, VectorOffset displayBuffIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, displayBuffIdsOffset.Value, 0);
	}

	public static VectorOffset CreateDisplayBuffIdsVector(FlatBufferBuilder builder, long[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddLong(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDisplayBuffIdsVectorBlock(FlatBufferBuilder builder, long[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDisplayBuffIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<long> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Count, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDisplayBuffIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<long>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDisplayBuffIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(8, numElems, 8);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IMonsterMergedHpBarSettings> EndIMonsterMergedHpBarSettings(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterMergedHpBarSettings>(builder.EndTable());
	}

	public IMonsterMergedHpBarSettingsT UnPack()
	{
		IMonsterMergedHpBarSettingsT monsterMergedHpBarSettingsT = new IMonsterMergedHpBarSettingsT();
		UnPackTo(monsterMergedHpBarSettingsT);
		return monsterMergedHpBarSettingsT;
	}

	public void UnPackTo(IMonsterMergedHpBarSettingsT _o)
	{
		_o.DisplayBuffIds = new List<long>();
		for (int i = 0; i < DisplayBuffIdsLength; i++)
		{
			_o.DisplayBuffIds.Add(DisplayBuffIds(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IMonsterMergedHpBarSettings> Pack(FlatBufferBuilder builder, IMonsterMergedHpBarSettingsT _o)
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
		VectorOffset displayBuffIdsOffset = default;
		if (_o.DisplayBuffIds != null)
		{
			long[] data = _o.DisplayBuffIds.ToArray();
			displayBuffIdsOffset = CreateDisplayBuffIdsVector(builder, data);
		}
		return CreateIMonsterMergedHpBarSettings(builder, displayBuffIdsOffset, _o.NullMask);
	}
}
