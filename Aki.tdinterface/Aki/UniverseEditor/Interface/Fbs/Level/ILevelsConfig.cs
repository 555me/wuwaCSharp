using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Level;

public struct ILevelsConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int LevelsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelsConfig GetRootAsILevelsConfig(ByteBuffer _bb)
	{
		return GetRootAsILevelsConfig(_bb, default);
	}

	public static ILevelsConfig GetRootAsILevelsConfig(ByteBuffer _bb, ILevelsConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelsConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ILevelConfig? Levels(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(ILevelConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILevelsConfig> CreateILevelsConfig(FlatBufferBuilder builder, VectorOffset LevelsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddLevels(builder, LevelsOffset);
		return EndILevelsConfig(builder);
	}

	public static void StartILevelsConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddLevels(FlatBufferBuilder builder, VectorOffset levelsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, levelsOffset.Value, 0);
	}

	public static VectorOffset CreateLevelsVector(FlatBufferBuilder builder, Offset<ILevelConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelsVectorBlock(FlatBufferBuilder builder, Offset<ILevelConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ILevelConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ILevelConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ILevelConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ILevelConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLevelsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ILevelsConfig> EndILevelsConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelsConfig>(builder.EndTable());
	}

	public ILevelsConfigT UnPack()
	{
		ILevelsConfigT levelsConfigT = new ILevelsConfigT();
		UnPackTo(levelsConfigT);
		return levelsConfigT;
	}

	public void UnPackTo(ILevelsConfigT _o)
	{
		_o.Levels = new List<ILevelConfigT>();
		for (int i = 0; i < LevelsLength; i++)
		{
			_o.Levels.Add(Levels(i).HasValue ? Levels(i).Value.UnPack() : null);
		}
	}

	public static Offset<ILevelsConfig> Pack(FlatBufferBuilder builder, ILevelsConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset levelsOffset = default;
		if (_o.Levels != null)
		{
			Offset<ILevelConfig>[] array = new Offset<ILevelConfig>[_o.Levels.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ILevelConfig.Pack(builder, _o.Levels[i]);
			}
			levelsOffset = CreateLevelsVector(builder, array);
		}
		return CreateILevelsConfig(builder, levelsOffset);
	}
}
