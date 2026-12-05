using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISwitchPermission : IFlatbufferObject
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

	public bool IsAllowClientSwitch
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static ISwitchPermission GetRootAsISwitchPermission(ByteBuffer _bb)
	{
		return GetRootAsISwitchPermission(_bb, default);
	}

	public static ISwitchPermission GetRootAsISwitchPermission(ByteBuffer _bb, ISwitchPermission obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwitchPermission __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string Levels(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<ISwitchPermission> CreateISwitchPermission(FlatBufferBuilder builder, ESwitchSubLevelsType Type = ESwitchSubLevelsType.Directly, bool IsAllowClientSwitch = false, VectorOffset LevelsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddLevels(builder, LevelsOffset);
		AddIsAllowClientSwitch(builder, IsAllowClientSwitch);
		AddType(builder, Type);
		return EndISwitchPermission(builder);
	}

	public static void StartISwitchPermission(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESwitchSubLevelsType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsAllowClientSwitch(FlatBufferBuilder builder, bool isAllowClientSwitch)
	{
		builder.AddBool(1, isAllowClientSwitch, false);
	}

	public static void AddLevels(FlatBufferBuilder builder, VectorOffset levelsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, levelsOffset.Value, 0);
	}

	public static VectorOffset CreateLevelsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLevelsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISwitchPermission> EndISwitchPermission(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISwitchPermission>(builder.EndTable());
	}

	public ISwitchPermissionT UnPack()
	{
		ISwitchPermissionT switchPermissionT = new ISwitchPermissionT();
		UnPackTo(switchPermissionT);
		return switchPermissionT;
	}

	public void UnPackTo(ISwitchPermissionT _o)
	{
		_o.Type = Type;
		_o.IsAllowClientSwitch = IsAllowClientSwitch;
		_o.Levels = new List<string>();
		for (int i = 0; i < LevelsLength; i++)
		{
			_o.Levels.Add(Levels(i));
		}
	}

	public static Offset<ISwitchPermission> Pack(FlatBufferBuilder builder, ISwitchPermissionT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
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
			StringOffset[] array = new StringOffset[_o.Levels.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.Levels[i]);
			}
			levelsOffset = CreateLevelsVector(builder, array);
		}
		return CreateISwitchPermission(builder, _o.Type, _o.IsAllowClientSwitch, levelsOffset);
	}
}
