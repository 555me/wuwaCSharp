using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IKillMonster : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int NormalAddTime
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

	public int SpecialTimeLength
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

	public static IKillMonster GetRootAsIKillMonster(ByteBuffer _bb)
	{
		return GetRootAsIKillMonster(_bb, default);
	}

	public static IKillMonster GetRootAsIKillMonster(ByteBuffer _bb, IKillMonster obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IKillMonster __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IKillSingleMonster? SpecialTime(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IKillSingleMonster).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IKillMonster> CreateIKillMonster(FlatBufferBuilder builder, int NormalAddTime = 0, VectorOffset SpecialTimeOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSpecialTime(builder, SpecialTimeOffset);
		AddNormalAddTime(builder, NormalAddTime);
		AddNullMask(builder, NullMask);
		return EndIKillMonster(builder);
	}

	public static void StartIKillMonster(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddNormalAddTime(FlatBufferBuilder builder, int normalAddTime)
	{
		builder.AddInt(0, normalAddTime, 0);
	}

	public static void AddSpecialTime(FlatBufferBuilder builder, VectorOffset specialTimeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, specialTimeOffset.Value, 0);
	}

	public static VectorOffset CreateSpecialTimeVector(FlatBufferBuilder builder, Offset<IKillSingleMonster>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecialTimeVectorBlock(FlatBufferBuilder builder, Offset<IKillSingleMonster>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IKillSingleMonster>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecialTimeVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IKillSingleMonster>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IKillSingleMonster>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecialTimeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IKillSingleMonster>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSpecialTimeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IKillMonster> EndIKillMonster(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IKillMonster>(builder.EndTable());
	}

	public IKillMonsterT UnPack()
	{
		IKillMonsterT killMonsterT = new IKillMonsterT();
		UnPackTo(killMonsterT);
		return killMonsterT;
	}

	public void UnPackTo(IKillMonsterT _o)
	{
		_o.NormalAddTime = NormalAddTime;
		_o.SpecialTime = new List<IKillSingleMonsterT>();
		for (int i = 0; i < SpecialTimeLength; i++)
		{
			_o.SpecialTime.Add(SpecialTime(i).HasValue ? SpecialTime(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IKillMonster> Pack(FlatBufferBuilder builder, IKillMonsterT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset specialTimeOffset = default;
		if (_o.SpecialTime != null)
		{
			Offset<IKillSingleMonster>[] array = new Offset<IKillSingleMonster>[_o.SpecialTime.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IKillSingleMonster.Pack(builder, _o.SpecialTime[i]);
			}
			specialTimeOffset = CreateSpecialTimeVector(builder, array);
		}
		return CreateIKillMonster(builder, _o.NormalAddTime, specialTimeOffset, _o.NullMask);
	}
}
