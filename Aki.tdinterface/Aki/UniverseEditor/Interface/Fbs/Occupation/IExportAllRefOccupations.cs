using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct IExportAllRefOccupations : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int QuestLength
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

	public int LevelPlayLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExportAllRefOccupations GetRootAsIExportAllRefOccupations(ByteBuffer _bb)
	{
		return GetRootAsIExportAllRefOccupations(_bb, default);
	}

	public static IExportAllRefOccupations GetRootAsIExportAllRefOccupations(ByteBuffer _bb, IExportAllRefOccupations obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExportAllRefOccupations __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IQuestAllRefOccupations? Quest(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IQuestAllRefOccupations).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ILevelPlayAllRefOccupations? LevelPlay(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ILevelPlayAllRefOccupations).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IExportAllRefOccupations> CreateIExportAllRefOccupations(FlatBufferBuilder builder, VectorOffset QuestOffset = default(VectorOffset), VectorOffset LevelPlayOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLevelPlay(builder, LevelPlayOffset);
		AddQuest(builder, QuestOffset);
		return EndIExportAllRefOccupations(builder);
	}

	public static void StartIExportAllRefOccupations(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddQuest(FlatBufferBuilder builder, VectorOffset questOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, questOffset.Value, 0);
	}

	public static VectorOffset CreateQuestVector(FlatBufferBuilder builder, Offset<IQuestAllRefOccupations>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestVectorBlock(FlatBufferBuilder builder, Offset<IQuestAllRefOccupations>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IQuestAllRefOccupations>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IQuestAllRefOccupations>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IQuestAllRefOccupations>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IQuestAllRefOccupations>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartQuestVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddLevelPlay(FlatBufferBuilder builder, VectorOffset levelPlayOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, levelPlayOffset.Value, 0);
	}

	public static VectorOffset CreateLevelPlayVector(FlatBufferBuilder builder, Offset<ILevelPlayAllRefOccupations>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlayVectorBlock(FlatBufferBuilder builder, Offset<ILevelPlayAllRefOccupations>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ILevelPlayAllRefOccupations>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlayVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ILevelPlayAllRefOccupations>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ILevelPlayAllRefOccupations>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlayVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ILevelPlayAllRefOccupations>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLevelPlayVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IExportAllRefOccupations> EndIExportAllRefOccupations(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExportAllRefOccupations>(builder.EndTable());
	}

	public IExportAllRefOccupationsT UnPack()
	{
		IExportAllRefOccupationsT exportAllRefOccupationsT = new IExportAllRefOccupationsT();
		UnPackTo(exportAllRefOccupationsT);
		return exportAllRefOccupationsT;
	}

	public void UnPackTo(IExportAllRefOccupationsT _o)
	{
		_o.Quest = new List<IQuestAllRefOccupationsT>();
		for (int i = 0; i < QuestLength; i++)
		{
			_o.Quest.Add(Quest(i).HasValue ? Quest(i).Value.UnPack() : null);
		}
		_o.LevelPlay = new List<ILevelPlayAllRefOccupationsT>();
		for (int j = 0; j < LevelPlayLength; j++)
		{
			_o.LevelPlay.Add(LevelPlay(j).HasValue ? LevelPlay(j).Value.UnPack() : null);
		}
	}

	public static Offset<IExportAllRefOccupations> Pack(FlatBufferBuilder builder, IExportAllRefOccupationsT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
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
		VectorOffset questOffset = default;
		if (_o.Quest != null)
		{
			Offset<IQuestAllRefOccupations>[] array = new Offset<IQuestAllRefOccupations>[_o.Quest.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IQuestAllRefOccupations.Pack(builder, _o.Quest[i]);
			}
			questOffset = CreateQuestVector(builder, array);
		}
		VectorOffset levelPlayOffset = default;
		if (_o.LevelPlay != null)
		{
			Offset<ILevelPlayAllRefOccupations>[] array2 = new Offset<ILevelPlayAllRefOccupations>[_o.LevelPlay.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = ILevelPlayAllRefOccupations.Pack(builder, _o.LevelPlay[j]);
			}
			levelPlayOffset = CreateLevelPlayVector(builder, array2);
		}
		return CreateIExportAllRefOccupations(builder, questOffset, levelPlayOffset);
	}
}
