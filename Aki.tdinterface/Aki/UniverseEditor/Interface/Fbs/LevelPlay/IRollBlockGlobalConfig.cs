using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRollBlockGlobalConfig : IFlatbufferObject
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

	public string GroupName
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

	public int LevelsLength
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

	public static IRollBlockGlobalConfig GetRootAsIRollBlockGlobalConfig(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockGlobalConfig(_bb, default);
	}

	public static IRollBlockGlobalConfig GetRootAsIRollBlockGlobalConfig(ByteBuffer _bb, IRollBlockGlobalConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockGlobalConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetGroupNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetGroupNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public IRollBlockLevelConfig? Levels(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IRollBlockLevelConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IRollBlockGlobalConfig> CreateIRollBlockGlobalConfig(FlatBufferBuilder builder, int Id = 0, StringOffset GroupNameOffset = default(StringOffset), VectorOffset LevelsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddLevels(builder, LevelsOffset);
		AddGroupName(builder, GroupNameOffset);
		AddId(builder, Id);
		return EndIRollBlockGlobalConfig(builder);
	}

	public static void StartIRollBlockGlobalConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddGroupName(FlatBufferBuilder builder, StringOffset groupNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, groupNameOffset.Value, 0);
	}

	public static void AddLevels(FlatBufferBuilder builder, VectorOffset levelsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, levelsOffset.Value, 0);
	}

	public static VectorOffset CreateLevelsVector(FlatBufferBuilder builder, Offset<IRollBlockLevelConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelsVectorBlock(FlatBufferBuilder builder, Offset<IRollBlockLevelConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IRollBlockLevelConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IRollBlockLevelConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IRollBlockLevelConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IRollBlockLevelConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLevelsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IRollBlockGlobalConfig> EndIRollBlockGlobalConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlockGlobalConfig>(builder.EndTable());
	}

	public IRollBlockGlobalConfigT UnPack()
	{
		IRollBlockGlobalConfigT rollBlockGlobalConfigT = new IRollBlockGlobalConfigT();
		UnPackTo(rollBlockGlobalConfigT);
		return rollBlockGlobalConfigT;
	}

	public void UnPackTo(IRollBlockGlobalConfigT _o)
	{
		_o.Id = Id;
		_o.GroupName = GroupName;
		_o.Levels = new List<IRollBlockLevelConfigT>();
		for (int i = 0; i < LevelsLength; i++)
		{
			_o.Levels.Add(Levels(i).HasValue ? Levels(i).Value.UnPack() : null);
		}
	}

	public static Offset<IRollBlockGlobalConfig> Pack(FlatBufferBuilder builder, IRollBlockGlobalConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset groupNameOffset = ((_o.GroupName == null) ? default(StringOffset) : builder.CreateString(_o.GroupName));
		VectorOffset levelsOffset = default;
		if (_o.Levels != null)
		{
			Offset<IRollBlockLevelConfig>[] array = new Offset<IRollBlockLevelConfig>[_o.Levels.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IRollBlockLevelConfig.Pack(builder, _o.Levels[i]);
			}
			levelsOffset = CreateLevelsVector(builder, array);
		}
		return CreateIRollBlockGlobalConfig(builder, _o.Id, groupNameOffset, levelsOffset);
	}
}
