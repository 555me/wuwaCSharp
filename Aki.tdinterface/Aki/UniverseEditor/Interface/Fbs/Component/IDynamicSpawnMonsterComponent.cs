using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicSpawnMonsterComponent : IFlatbufferObject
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

	public int GroupLength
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

	public static IDynamicSpawnMonsterComponent GetRootAsIDynamicSpawnMonsterComponent(ByteBuffer _bb)
	{
		return GetRootAsIDynamicSpawnMonsterComponent(_bb, default);
	}

	public static IDynamicSpawnMonsterComponent GetRootAsIDynamicSpawnMonsterComponent(ByteBuffer _bb, IDynamicSpawnMonsterComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicSpawnMonsterComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IConditionSpawnMonster? Group(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionSpawnMonster).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IDynamicSpawnMonsterComponent> CreateIDynamicSpawnMonsterComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset GroupOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddGroup(builder, GroupOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIDynamicSpawnMonsterComponent(builder);
	}

	public static void StartIDynamicSpawnMonsterComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddGroup(FlatBufferBuilder builder, VectorOffset groupOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, groupOffset.Value, 0);
	}

	public static VectorOffset CreateGroupVector(FlatBufferBuilder builder, Offset<IConditionSpawnMonster>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupVectorBlock(FlatBufferBuilder builder, Offset<IConditionSpawnMonster>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConditionSpawnMonster>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConditionSpawnMonster>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConditionSpawnMonster>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConditionSpawnMonster>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGroupVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IDynamicSpawnMonsterComponent> EndIDynamicSpawnMonsterComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicSpawnMonsterComponent>(builder.EndTable());
	}

	public IDynamicSpawnMonsterComponentT UnPack()
	{
		IDynamicSpawnMonsterComponentT dynamicSpawnMonsterComponentT = new IDynamicSpawnMonsterComponentT();
		UnPackTo(dynamicSpawnMonsterComponentT);
		return dynamicSpawnMonsterComponentT;
	}

	public void UnPackTo(IDynamicSpawnMonsterComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Group = new List<IConditionSpawnMonsterT>();
		for (int i = 0; i < GroupLength; i++)
		{
			_o.Group.Add(Group(i).HasValue ? Group(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IDynamicSpawnMonsterComponent> Pack(FlatBufferBuilder builder, IDynamicSpawnMonsterComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset groupOffset = default;
		if (_o.Group != null)
		{
			Offset<IConditionSpawnMonster>[] array = new Offset<IConditionSpawnMonster>[_o.Group.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IConditionSpawnMonster.Pack(builder, _o.Group[i]);
			}
			groupOffset = CreateGroupVector(builder, array);
		}
		return CreateIDynamicSpawnMonsterComponent(builder, _o.Disabled, groupOffset, _o.NullMask);
	}
}
