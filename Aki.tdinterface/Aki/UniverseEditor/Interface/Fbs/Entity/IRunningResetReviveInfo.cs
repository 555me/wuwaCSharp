using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IRunningResetReviveInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ResetDatasLength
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

	public int ReviveDatasLength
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

	public static IRunningResetReviveInfo GetRootAsIRunningResetReviveInfo(ByteBuffer _bb)
	{
		return GetRootAsIRunningResetReviveInfo(_bb, default);
	}

	public static IRunningResetReviveInfo GetRootAsIRunningResetReviveInfo(ByteBuffer _bb, IRunningResetReviveInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRunningResetReviveInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IInstEntityData? ResetDatas(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IInstEntityData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IInstEntityData? ReviveDatas(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IInstEntityData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IRunningResetReviveInfo> CreateIRunningResetReviveInfo(FlatBufferBuilder builder, VectorOffset ResetDatasOffset = default(VectorOffset), VectorOffset ReviveDatasOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddReviveDatas(builder, ReviveDatasOffset);
		AddResetDatas(builder, ResetDatasOffset);
		AddNullMask(builder, NullMask);
		return EndIRunningResetReviveInfo(builder);
	}

	public static void StartIRunningResetReviveInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddResetDatas(FlatBufferBuilder builder, VectorOffset resetDatasOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, resetDatasOffset.Value, 0);
	}

	public static VectorOffset CreateResetDatasVector(FlatBufferBuilder builder, Offset<IInstEntityData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateResetDatasVectorBlock(FlatBufferBuilder builder, Offset<IInstEntityData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IInstEntityData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateResetDatasVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IInstEntityData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IInstEntityData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateResetDatasVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IInstEntityData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartResetDatasVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddReviveDatas(FlatBufferBuilder builder, VectorOffset reviveDatasOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, reviveDatasOffset.Value, 0);
	}

	public static VectorOffset CreateReviveDatasVector(FlatBufferBuilder builder, Offset<IInstEntityData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateReviveDatasVectorBlock(FlatBufferBuilder builder, Offset<IInstEntityData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IInstEntityData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReviveDatasVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IInstEntityData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IInstEntityData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReviveDatasVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IInstEntityData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartReviveDatasVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IRunningResetReviveInfo> EndIRunningResetReviveInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRunningResetReviveInfo>(builder.EndTable());
	}

	public IRunningResetReviveInfoT UnPack()
	{
		IRunningResetReviveInfoT runningResetReviveInfoT = new IRunningResetReviveInfoT();
		UnPackTo(runningResetReviveInfoT);
		return runningResetReviveInfoT;
	}

	public void UnPackTo(IRunningResetReviveInfoT _o)
	{
		_o.ResetDatas = new List<IInstEntityDataT>();
		for (int i = 0; i < ResetDatasLength; i++)
		{
			_o.ResetDatas.Add(ResetDatas(i).HasValue ? ResetDatas(i).Value.UnPack() : null);
		}
		_o.ReviveDatas = new List<IInstEntityDataT>();
		for (int j = 0; j < ReviveDatasLength; j++)
		{
			_o.ReviveDatas.Add(ReviveDatas(j).HasValue ? ReviveDatas(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IRunningResetReviveInfo> Pack(FlatBufferBuilder builder, IRunningResetReviveInfoT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset resetDatasOffset = default;
		if (_o.ResetDatas != null)
		{
			Offset<IInstEntityData>[] array = new Offset<IInstEntityData>[_o.ResetDatas.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IInstEntityData.Pack(builder, _o.ResetDatas[i]);
			}
			resetDatasOffset = CreateResetDatasVector(builder, array);
		}
		VectorOffset reviveDatasOffset = default;
		if (_o.ReviveDatas != null)
		{
			Offset<IInstEntityData>[] array2 = new Offset<IInstEntityData>[_o.ReviveDatas.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IInstEntityData.Pack(builder, _o.ReviveDatas[j]);
			}
			reviveDatasOffset = CreateReviveDatasVector(builder, array2);
		}
		return CreateIRunningResetReviveInfo(builder, resetDatasOffset, reviveDatasOffset, _o.NullMask);
	}
}
