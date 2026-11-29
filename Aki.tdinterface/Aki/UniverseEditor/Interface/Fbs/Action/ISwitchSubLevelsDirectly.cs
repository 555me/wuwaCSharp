using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISwitchSubLevelsDirectly : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESwitchSubLevelsType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESwitchSubLevelsType.Directly;
			}
			return (ESwitchSubLevelsType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LoadLevelsLength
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

	public int UnloadLevelsLength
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

	public int TeleportEntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsWaitForSwitchComplete
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static ISwitchSubLevelsDirectly GetRootAsISwitchSubLevelsDirectly(ByteBuffer _bb)
	{
		return GetRootAsISwitchSubLevelsDirectly(_bb, default);
	}

	public static ISwitchSubLevelsDirectly GetRootAsISwitchSubLevelsDirectly(ByteBuffer _bb, ISwitchSubLevelsDirectly obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwitchSubLevelsDirectly __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string LoadLevels(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string UnloadLevels(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<ISwitchSubLevelsDirectly> CreateISwitchSubLevelsDirectly(FlatBufferBuilder builder, ESwitchSubLevelsType Type = ESwitchSubLevelsType.Directly, VectorOffset LoadLevelsOffset = default(VectorOffset), VectorOffset UnloadLevelsOffset = default(VectorOffset), int TeleportEntityId = 0, bool IsWaitForSwitchComplete = false, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddTeleportEntityId(builder, TeleportEntityId);
		AddUnloadLevels(builder, UnloadLevelsOffset);
		AddLoadLevels(builder, LoadLevelsOffset);
		AddNullMask(builder, NullMask);
		AddIsWaitForSwitchComplete(builder, IsWaitForSwitchComplete);
		AddType(builder, Type);
		return EndISwitchSubLevelsDirectly(builder);
	}

	public static void StartISwitchSubLevelsDirectly(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ESwitchSubLevelsType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLoadLevels(FlatBufferBuilder builder, VectorOffset loadLevelsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, loadLevelsOffset.Value, 0);
	}

	public static VectorOffset CreateLoadLevelsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLoadLevelsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLoadLevelsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLoadLevelsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLoadLevelsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddUnloadLevels(FlatBufferBuilder builder, VectorOffset unloadLevelsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, unloadLevelsOffset.Value, 0);
	}

	public static VectorOffset CreateUnloadLevelsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateUnloadLevelsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateUnloadLevelsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateUnloadLevelsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartUnloadLevelsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTeleportEntityId(FlatBufferBuilder builder, int teleportEntityId)
	{
		builder.AddInt(3, teleportEntityId, 0);
	}

	public static void AddIsWaitForSwitchComplete(FlatBufferBuilder builder, bool isWaitForSwitchComplete)
	{
		builder.AddBool(4, isWaitForSwitchComplete, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ISwitchSubLevelsDirectly> EndISwitchSubLevelsDirectly(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISwitchSubLevelsDirectly>(builder.EndTable());
	}

	public ISwitchSubLevelsDirectlyT UnPack()
	{
		ISwitchSubLevelsDirectlyT switchSubLevelsDirectlyT = new ISwitchSubLevelsDirectlyT();
		UnPackTo(switchSubLevelsDirectlyT);
		return switchSubLevelsDirectlyT;
	}

	public void UnPackTo(ISwitchSubLevelsDirectlyT _o)
	{
		_o.Type = Type;
		_o.LoadLevels = new List<string>();
		for (int i = 0; i < LoadLevelsLength; i++)
		{
			_o.LoadLevels.Add(LoadLevels(i));
		}
		_o.UnloadLevels = new List<string>();
		for (int j = 0; j < UnloadLevelsLength; j++)
		{
			_o.UnloadLevels.Add(UnloadLevels(j));
		}
		_o.TeleportEntityId = TeleportEntityId;
		_o.IsWaitForSwitchComplete = IsWaitForSwitchComplete;
		_o.NullMask = NullMask;
	}

	public static Offset<ISwitchSubLevelsDirectly> Pack(FlatBufferBuilder builder, ISwitchSubLevelsDirectlyT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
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
		VectorOffset loadLevelsOffset = default;
		if (_o.LoadLevels != null)
		{
			StringOffset[] array = new StringOffset[_o.LoadLevels.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.LoadLevels[i]);
			}
			loadLevelsOffset = CreateLoadLevelsVector(builder, array);
		}
		VectorOffset unloadLevelsOffset = default;
		if (_o.UnloadLevels != null)
		{
			StringOffset[] array2 = new StringOffset[_o.UnloadLevels.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = builder.CreateString(_o.UnloadLevels[j]);
			}
			unloadLevelsOffset = CreateUnloadLevelsVector(builder, array2);
		}
		return CreateISwitchSubLevelsDirectly(builder, _o.Type, loadLevelsOffset, unloadLevelsOffset, _o.TeleportEntityId, _o.IsWaitForSwitchComplete, _o.NullMask);
	}
}
