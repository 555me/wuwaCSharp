using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Level;

public struct ILevelConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public string Name
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ContentPath
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsPartition
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IMainWpPartitionData? PartitionData
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IMainWpPartitionData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsTest
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelConfig GetRootAsILevelConfig(ByteBuffer _bb)
	{
		return GetRootAsILevelConfig(_bb, default);
	}

	public static ILevelConfig GetRootAsILevelConfig(ByteBuffer _bb, ILevelConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetContentPathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetContentPathArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ILevelConfig> CreateILevelConfig(FlatBufferBuilder builder, int Id = 0, StringOffset NameOffset = default(StringOffset), StringOffset ContentPathOffset = default(StringOffset), bool IsPartition = false, Offset<IMainWpPartitionData> PartitionDataOffset = default(Offset<IMainWpPartitionData>), bool IsTest = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddPartitionData(builder, PartitionDataOffset);
		AddContentPath(builder, ContentPathOffset);
		AddName(builder, NameOffset);
		AddId(builder, Id);
		AddIsTest(builder, IsTest);
		AddIsPartition(builder, IsPartition);
		return EndILevelConfig(builder);
	}

	public static void StartILevelConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nameOffset.Value, 0);
	}

	public static void AddContentPath(FlatBufferBuilder builder, StringOffset contentPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, contentPathOffset.Value, 0);
	}

	public static void AddIsPartition(FlatBufferBuilder builder, bool isPartition)
	{
		builder.AddBool(3, isPartition, false);
	}

	public static void AddPartitionData(FlatBufferBuilder builder, Offset<IMainWpPartitionData> partitionDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, partitionDataOffset.Value, 0);
	}

	public static void AddIsTest(FlatBufferBuilder builder, bool isTest)
	{
		builder.AddBool(5, isTest, false);
	}

	public static Offset<ILevelConfig> EndILevelConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelConfig>(builder.EndTable());
	}

	public ILevelConfigT UnPack()
	{
		ILevelConfigT levelConfigT = new ILevelConfigT();
		UnPackTo(levelConfigT);
		return levelConfigT;
	}

	public void UnPackTo(ILevelConfigT _o)
	{
		_o.Id = Id;
		_o.Name = Name;
		_o.ContentPath = ContentPath;
		_o.IsPartition = IsPartition;
		_o.PartitionData = (PartitionData.HasValue ? PartitionData.Value.UnPack() : null);
		_o.IsTest = IsTest;
	}

	public static Offset<ILevelConfig> Pack(FlatBufferBuilder builder, ILevelConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		StringOffset contentPathOffset = ((_o.ContentPath == null) ? default(StringOffset) : builder.CreateString(_o.ContentPath));
		Offset<IMainWpPartitionData> partitionDataOffset = ((_o.PartitionData == null) ? default(Offset<IMainWpPartitionData>) : IMainWpPartitionData.Pack(builder, _o.PartitionData));
		return CreateILevelConfig(builder, _o.Id, nameOffset, contentPathOffset, _o.IsPartition, partitionDataOffset, _o.IsTest);
	}
}
