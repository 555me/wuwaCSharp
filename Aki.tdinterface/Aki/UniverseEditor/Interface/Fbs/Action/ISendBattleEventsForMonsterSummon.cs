using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISendBattleEventsForMonsterSummon : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExecBattleActionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExecBattleActionType.SetBattleTags;
			}
			return (EExecBattleActionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ConfigsLength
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

	public static ISendBattleEventsForMonsterSummon GetRootAsISendBattleEventsForMonsterSummon(ByteBuffer _bb)
	{
		return GetRootAsISendBattleEventsForMonsterSummon(_bb, default);
	}

	public static ISendBattleEventsForMonsterSummon GetRootAsISendBattleEventsForMonsterSummon(ByteBuffer _bb, ISendBattleEventsForMonsterSummon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISendBattleEventsForMonsterSummon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISendBattleEventsForMonsterSummonConfig? Configs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISendBattleEventsForMonsterSummonConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISendBattleEventsForMonsterSummon> CreateISendBattleEventsForMonsterSummon(FlatBufferBuilder builder, EExecBattleActionType Type = EExecBattleActionType.SetBattleTags, VectorOffset ConfigsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConfigs(builder, ConfigsOffset);
		AddType(builder, Type);
		return EndISendBattleEventsForMonsterSummon(builder);
	}

	public static void StartISendBattleEventsForMonsterSummon(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EExecBattleActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConfigs(FlatBufferBuilder builder, VectorOffset configsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, configsOffset.Value, 0);
	}

	public static VectorOffset CreateConfigsVector(FlatBufferBuilder builder, Offset<ISendBattleEventsForMonsterSummonConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, Offset<ISendBattleEventsForMonsterSummonConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISendBattleEventsForMonsterSummonConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISendBattleEventsForMonsterSummonConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISendBattleEventsForMonsterSummonConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISendBattleEventsForMonsterSummonConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISendBattleEventsForMonsterSummon> EndISendBattleEventsForMonsterSummon(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISendBattleEventsForMonsterSummon>(builder.EndTable());
	}

	public ISendBattleEventsForMonsterSummonT UnPack()
	{
		ISendBattleEventsForMonsterSummonT sendBattleEventsForMonsterSummonT = new ISendBattleEventsForMonsterSummonT();
		UnPackTo(sendBattleEventsForMonsterSummonT);
		return sendBattleEventsForMonsterSummonT;
	}

	public void UnPackTo(ISendBattleEventsForMonsterSummonT _o)
	{
		_o.Type = Type;
		_o.Configs = new List<ISendBattleEventsForMonsterSummonConfigT>();
		for (int i = 0; i < ConfigsLength; i++)
		{
			_o.Configs.Add(Configs(i).HasValue ? Configs(i).Value.UnPack() : null);
		}
	}

	public static Offset<ISendBattleEventsForMonsterSummon> Pack(FlatBufferBuilder builder, ISendBattleEventsForMonsterSummonT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset configsOffset = default;
		if (_o.Configs != null)
		{
			Offset<ISendBattleEventsForMonsterSummonConfig>[] array = new Offset<ISendBattleEventsForMonsterSummonConfig>[_o.Configs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISendBattleEventsForMonsterSummonConfig.Pack(builder, _o.Configs[i]);
			}
			configsOffset = CreateConfigsVector(builder, array);
		}
		return CreateISendBattleEventsForMonsterSummon(builder, _o.Type, configsOffset);
	}
}
