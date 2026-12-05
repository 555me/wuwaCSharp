using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITargetGearGroupComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Type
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

	public int GroupConfigsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ITargetGearGroupComponent GetRootAsITargetGearGroupComponent(ByteBuffer _bb)
	{
		return GetRootAsITargetGearGroupComponent(_bb, default);
	}

	public static ITargetGearGroupComponent GetRootAsITargetGearGroupComponent(ByteBuffer _bb, ITargetGearGroupComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITargetGearGroupComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTypeBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTypeArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public ITargetGearGroupConfig? GroupConfigs(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(ITargetGearGroupConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ITargetGearGroupComponent> CreateITargetGearGroupComponent(FlatBufferBuilder builder, bool Disabled = false, StringOffset TypeOffset = default(StringOffset), VectorOffset GroupConfigsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddGroupConfigs(builder, GroupConfigsOffset);
		AddType(builder, TypeOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndITargetGearGroupComponent(builder);
	}

	public static void StartITargetGearGroupComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddType(FlatBufferBuilder builder, StringOffset typeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, typeOffset.Value, 0);
	}

	public static void AddGroupConfigs(FlatBufferBuilder builder, VectorOffset groupConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, groupConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateGroupConfigsVector(FlatBufferBuilder builder, Offset<ITargetGearGroupConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupConfigsVectorBlock(FlatBufferBuilder builder, Offset<ITargetGearGroupConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ITargetGearGroupConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ITargetGearGroupConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ITargetGearGroupConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ITargetGearGroupConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGroupConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ITargetGearGroupComponent> EndITargetGearGroupComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITargetGearGroupComponent>(builder.EndTable());
	}

	public ITargetGearGroupComponentT UnPack()
	{
		ITargetGearGroupComponentT targetGearGroupComponentT = new ITargetGearGroupComponentT();
		UnPackTo(targetGearGroupComponentT);
		return targetGearGroupComponentT;
	}

	public void UnPackTo(ITargetGearGroupComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Type = Type;
		_o.GroupConfigs = new List<ITargetGearGroupConfigT>();
		for (int i = 0; i < GroupConfigsLength; i++)
		{
			_o.GroupConfigs.Add(GroupConfigs(i).HasValue ? GroupConfigs(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ITargetGearGroupComponent> Pack(FlatBufferBuilder builder, ITargetGearGroupComponentT _o)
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
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset typeOffset = ((_o.Type == null) ? default(StringOffset) : builder.CreateString(_o.Type));
		VectorOffset groupConfigsOffset = default;
		if (_o.GroupConfigs != null)
		{
			Offset<ITargetGearGroupConfig>[] array = new Offset<ITargetGearGroupConfig>[_o.GroupConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ITargetGearGroupConfig.Pack(builder, _o.GroupConfigs[i]);
			}
			groupConfigsOffset = CreateGroupConfigsVector(builder, array);
		}
		return CreateITargetGearGroupComponent(builder, _o.Disabled, typeOffset, groupConfigsOffset, _o.NullMask);
	}
}
