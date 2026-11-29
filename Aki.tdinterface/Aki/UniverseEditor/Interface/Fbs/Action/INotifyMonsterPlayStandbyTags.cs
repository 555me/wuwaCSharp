using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INotifyMonsterPlayStandbyTags : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetBattleStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetBattleStateType.SetBattleTag;
			}
			return (ESetBattleStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int StandbyConfigsLength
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

	public static INotifyMonsterPlayStandbyTags GetRootAsINotifyMonsterPlayStandbyTags(ByteBuffer _bb)
	{
		return GetRootAsINotifyMonsterPlayStandbyTags(_bb, default);
	}

	public static INotifyMonsterPlayStandbyTags GetRootAsINotifyMonsterPlayStandbyTags(ByteBuffer _bb, INotifyMonsterPlayStandbyTags obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INotifyMonsterPlayStandbyTags __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IMonsterStandByConfig? StandbyConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IMonsterStandByConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<INotifyMonsterPlayStandbyTags> CreateINotifyMonsterPlayStandbyTags(FlatBufferBuilder builder, ESetBattleStateType Type = ESetBattleStateType.SetBattleTag, VectorOffset StandbyConfigsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddStandbyConfigs(builder, StandbyConfigsOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndINotifyMonsterPlayStandbyTags(builder);
	}

	public static void StartINotifyMonsterPlayStandbyTags(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESetBattleStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStandbyConfigs(FlatBufferBuilder builder, VectorOffset standbyConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, standbyConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateStandbyConfigsVector(FlatBufferBuilder builder, Offset<IMonsterStandByConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStandbyConfigsVectorBlock(FlatBufferBuilder builder, Offset<IMonsterStandByConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IMonsterStandByConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStandbyConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IMonsterStandByConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IMonsterStandByConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStandbyConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IMonsterStandByConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStandbyConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<INotifyMonsterPlayStandbyTags> EndINotifyMonsterPlayStandbyTags(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INotifyMonsterPlayStandbyTags>(builder.EndTable());
	}

	public INotifyMonsterPlayStandbyTagsT UnPack()
	{
		INotifyMonsterPlayStandbyTagsT notifyMonsterPlayStandbyTagsT = new INotifyMonsterPlayStandbyTagsT();
		UnPackTo(notifyMonsterPlayStandbyTagsT);
		return notifyMonsterPlayStandbyTagsT;
	}

	public void UnPackTo(INotifyMonsterPlayStandbyTagsT _o)
	{
		_o.Type = Type;
		_o.StandbyConfigs = new List<IMonsterStandByConfigT>();
		for (int i = 0; i < StandbyConfigsLength; i++)
		{
			_o.StandbyConfigs.Add(StandbyConfigs(i).HasValue ? StandbyConfigs(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<INotifyMonsterPlayStandbyTags> Pack(FlatBufferBuilder builder, INotifyMonsterPlayStandbyTagsT _o)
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
		VectorOffset standbyConfigsOffset = default;
		if (_o.StandbyConfigs != null)
		{
			Offset<IMonsterStandByConfig>[] array = new Offset<IMonsterStandByConfig>[_o.StandbyConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IMonsterStandByConfig.Pack(builder, _o.StandbyConfigs[i]);
			}
			standbyConfigsOffset = CreateStandbyConfigsVector(builder, array);
		}
		return CreateINotifyMonsterPlayStandbyTags(builder, _o.Type, standbyConfigsOffset, _o.NullMask);
	}
}
