using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISpawnTemplateEntityConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TemplateBpType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IVectorInfo? PosOffset
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? RotOffset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int GroupTypesLength
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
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

	public static ISpawnTemplateEntityConfig GetRootAsISpawnTemplateEntityConfig(ByteBuffer _bb)
	{
		return GetRootAsISpawnTemplateEntityConfig(_bb, default);
	}

	public static ISpawnTemplateEntityConfig GetRootAsISpawnTemplateEntityConfig(ByteBuffer _bb, ISpawnTemplateEntityConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpawnTemplateEntityConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTemplateBpTypeBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTemplateBpTypeArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public ETemplateEntityGroupType GroupTypes(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return ETemplateEntityGroupType.None;
		}
		return (ETemplateEntityGroupType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<ETemplateEntityGroupType> GetGroupTypesBytes()
	{
		return __p.__vector_as_span<ETemplateEntityGroupType>(10, 1);
	}

	public ETemplateEntityGroupType[] GetGroupTypesArray()
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		ETemplateEntityGroupType[] array = new ETemplateEntityGroupType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (ETemplateEntityGroupType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<ISpawnTemplateEntityConfig> CreateISpawnTemplateEntityConfig(FlatBufferBuilder builder, StringOffset TemplateBpTypeOffset = default(StringOffset), Offset<IVectorInfo> PosOffsetOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RotOffsetOffset = default(Offset<IVectorInfo>), VectorOffset GroupTypesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddGroupTypes(builder, GroupTypesOffset);
		AddRotOffset(builder, RotOffsetOffset);
		AddPosOffset(builder, PosOffsetOffset);
		AddTemplateBpType(builder, TemplateBpTypeOffset);
		AddNullMask(builder, NullMask);
		return EndISpawnTemplateEntityConfig(builder);
	}

	public static void StartISpawnTemplateEntityConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddTemplateBpType(FlatBufferBuilder builder, StringOffset templateBpTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, templateBpTypeOffset.Value, 0);
	}

	public static void AddPosOffset(FlatBufferBuilder builder, Offset<IVectorInfo> posOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, posOffsetOffset.Value, 0);
	}

	public static void AddRotOffset(FlatBufferBuilder builder, Offset<IVectorInfo> rotOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, rotOffsetOffset.Value, 0);
	}

	public static void AddGroupTypes(FlatBufferBuilder builder, VectorOffset groupTypesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, groupTypesOffset.Value, 0);
	}

	public static VectorOffset CreateGroupTypesVector(FlatBufferBuilder builder, ETemplateEntityGroupType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupTypesVectorBlock(FlatBufferBuilder builder, ETemplateEntityGroupType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<ETemplateEntityGroupType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupTypesVectorBlock(FlatBufferBuilder builder, ArraySegment<ETemplateEntityGroupType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<ETemplateEntityGroupType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupTypesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<ETemplateEntityGroupType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGroupTypesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ISpawnTemplateEntityConfig> EndISpawnTemplateEntityConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpawnTemplateEntityConfig>(builder.EndTable());
	}

	public ISpawnTemplateEntityConfigT UnPack()
	{
		ISpawnTemplateEntityConfigT spawnTemplateEntityConfigT = new ISpawnTemplateEntityConfigT();
		UnPackTo(spawnTemplateEntityConfigT);
		return spawnTemplateEntityConfigT;
	}

	public void UnPackTo(ISpawnTemplateEntityConfigT _o)
	{
		_o.TemplateBpType = TemplateBpType;
		_o.PosOffset = (PosOffset.HasValue ? PosOffset.Value.UnPack() : null);
		_o.RotOffset = (RotOffset.HasValue ? RotOffset.Value.UnPack() : null);
		_o.GroupTypes = new List<ETemplateEntityGroupType>();
		for (int i = 0; i < GroupTypesLength; i++)
		{
			_o.GroupTypes.Add(GroupTypes(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ISpawnTemplateEntityConfig> Pack(FlatBufferBuilder builder, ISpawnTemplateEntityConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset templateBpTypeOffset = ((_o.TemplateBpType == null) ? default(StringOffset) : builder.CreateString(_o.TemplateBpType));
		Offset<IVectorInfo> posOffsetOffset = ((_o.PosOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.PosOffset));
		Offset<IVectorInfo> rotOffsetOffset = ((_o.RotOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.RotOffset));
		VectorOffset groupTypesOffset = default;
		if (_o.GroupTypes != null)
		{
			ETemplateEntityGroupType[] data = _o.GroupTypes.ToArray();
			groupTypesOffset = CreateGroupTypesVector(builder, data);
		}
		return CreateISpawnTemplateEntityConfig(builder, templateBpTypeOffset, posOffsetOffset, rotOffsetOffset, groupTypesOffset, _o.NullMask);
	}
}
