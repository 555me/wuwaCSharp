using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct ILevelPlayAllRefOccupations : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int LevelPlayId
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

	public int LevelPlayOpenOccupationsLength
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

	public int NodeOccupationsLength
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

	public static ILevelPlayAllRefOccupations GetRootAsILevelPlayAllRefOccupations(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayAllRefOccupations(_bb, default);
	}

	public static ILevelPlayAllRefOccupations GetRootAsILevelPlayAllRefOccupations(ByteBuffer _bb, ILevelPlayAllRefOccupations obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayAllRefOccupations __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public INodeRefOccupationData? LevelPlayOpenOccupations(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(INodeRefOccupationData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public INodeRefOccupations? NodeOccupations(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(INodeRefOccupations).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILevelPlayAllRefOccupations> CreateILevelPlayAllRefOccupations(FlatBufferBuilder builder, int LevelPlayId = 0, VectorOffset LevelPlayOpenOccupationsOffset = default(VectorOffset), VectorOffset NodeOccupationsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNodeOccupations(builder, NodeOccupationsOffset);
		AddLevelPlayOpenOccupations(builder, LevelPlayOpenOccupationsOffset);
		AddLevelPlayId(builder, LevelPlayId);
		return EndILevelPlayAllRefOccupations(builder);
	}

	public static void StartILevelPlayAllRefOccupations(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddLevelPlayId(FlatBufferBuilder builder, int levelPlayId)
	{
		builder.AddInt(0, levelPlayId, 0);
	}

	public static void AddLevelPlayOpenOccupations(FlatBufferBuilder builder, VectorOffset levelPlayOpenOccupationsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, levelPlayOpenOccupationsOffset.Value, 0);
	}

	public static VectorOffset CreateLevelPlayOpenOccupationsVector(FlatBufferBuilder builder, Offset<INodeRefOccupationData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlayOpenOccupationsVectorBlock(FlatBufferBuilder builder, Offset<INodeRefOccupationData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<INodeRefOccupationData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlayOpenOccupationsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<INodeRefOccupationData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<INodeRefOccupationData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlayOpenOccupationsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<INodeRefOccupationData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLevelPlayOpenOccupationsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNodeOccupations(FlatBufferBuilder builder, VectorOffset nodeOccupationsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, nodeOccupationsOffset.Value, 0);
	}

	public static VectorOffset CreateNodeOccupationsVector(FlatBufferBuilder builder, Offset<INodeRefOccupations>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNodeOccupationsVectorBlock(FlatBufferBuilder builder, Offset<INodeRefOccupations>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<INodeRefOccupations>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNodeOccupationsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<INodeRefOccupations>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<INodeRefOccupations>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNodeOccupationsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<INodeRefOccupations>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNodeOccupationsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ILevelPlayAllRefOccupations> EndILevelPlayAllRefOccupations(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayAllRefOccupations>(builder.EndTable());
	}

	public ILevelPlayAllRefOccupationsT UnPack()
	{
		ILevelPlayAllRefOccupationsT levelPlayAllRefOccupationsT = new ILevelPlayAllRefOccupationsT();
		UnPackTo(levelPlayAllRefOccupationsT);
		return levelPlayAllRefOccupationsT;
	}

	public void UnPackTo(ILevelPlayAllRefOccupationsT _o)
	{
		_o.LevelPlayId = LevelPlayId;
		_o.LevelPlayOpenOccupations = new List<INodeRefOccupationDataT>();
		for (int i = 0; i < LevelPlayOpenOccupationsLength; i++)
		{
			_o.LevelPlayOpenOccupations.Add(LevelPlayOpenOccupations(i).HasValue ? LevelPlayOpenOccupations(i).Value.UnPack() : null);
		}
		_o.NodeOccupations = new List<INodeRefOccupationsT>();
		for (int j = 0; j < NodeOccupationsLength; j++)
		{
			_o.NodeOccupations.Add(NodeOccupations(j).HasValue ? NodeOccupations(j).Value.UnPack() : null);
		}
	}

	public static Offset<ILevelPlayAllRefOccupations> Pack(FlatBufferBuilder builder, ILevelPlayAllRefOccupationsT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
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
		VectorOffset levelPlayOpenOccupationsOffset = default;
		if (_o.LevelPlayOpenOccupations != null)
		{
			Offset<INodeRefOccupationData>[] array = new Offset<INodeRefOccupationData>[_o.LevelPlayOpenOccupations.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = INodeRefOccupationData.Pack(builder, _o.LevelPlayOpenOccupations[i]);
			}
			levelPlayOpenOccupationsOffset = CreateLevelPlayOpenOccupationsVector(builder, array);
		}
		VectorOffset nodeOccupationsOffset = default;
		if (_o.NodeOccupations != null)
		{
			Offset<INodeRefOccupations>[] array2 = new Offset<INodeRefOccupations>[_o.NodeOccupations.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = INodeRefOccupations.Pack(builder, _o.NodeOccupations[j]);
			}
			nodeOccupationsOffset = CreateNodeOccupationsVector(builder, array2);
		}
		return CreateILevelPlayAllRefOccupations(builder, _o.LevelPlayId, levelPlayOpenOccupationsOffset, nodeOccupationsOffset);
	}
}
