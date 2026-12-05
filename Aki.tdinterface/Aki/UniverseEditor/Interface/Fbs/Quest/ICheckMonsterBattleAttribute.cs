using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICheckMonsterBattleAttribute : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetBattleAttribute Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetBattleAttribute.Player;
			}
			return (ETargetBattleAttribute)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IHealthAttributeToTarget? Option
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IHealthAttributeToTarget).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EntityIdsLength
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

	public static ICheckMonsterBattleAttribute GetRootAsICheckMonsterBattleAttribute(ByteBuffer _bb)
	{
		return GetRootAsICheckMonsterBattleAttribute(_bb, default);
	}

	public static ICheckMonsterBattleAttribute GetRootAsICheckMonsterBattleAttribute(ByteBuffer _bb, ICheckMonsterBattleAttribute obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckMonsterBattleAttribute __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int EntityIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetEntityIdsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public static Offset<ICheckMonsterBattleAttribute> CreateICheckMonsterBattleAttribute(FlatBufferBuilder builder, ETargetBattleAttribute Type = ETargetBattleAttribute.Player, Offset<IHealthAttributeToTarget> OptionOffset = default(Offset<IHealthAttributeToTarget>), VectorOffset EntityIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEntityIds(builder, EntityIdsOffset);
		AddOption(builder, OptionOffset);
		AddType(builder, Type);
		return EndICheckMonsterBattleAttribute(builder);
	}

	public static void StartICheckMonsterBattleAttribute(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetBattleAttribute type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOption(FlatBufferBuilder builder, Offset<IHealthAttributeToTarget> optionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, optionOffset.Value, 0);
	}

	public static void AddEntityIds(FlatBufferBuilder builder, VectorOffset entityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, entityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ICheckMonsterBattleAttribute> EndICheckMonsterBattleAttribute(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckMonsterBattleAttribute>(builder.EndTable());
	}

	public ICheckMonsterBattleAttributeT UnPack()
	{
		ICheckMonsterBattleAttributeT checkMonsterBattleAttributeT = new ICheckMonsterBattleAttributeT();
		UnPackTo(checkMonsterBattleAttributeT);
		return checkMonsterBattleAttributeT;
	}

	public void UnPackTo(ICheckMonsterBattleAttributeT _o)
	{
		_o.Type = Type;
		_o.Option = (Option.HasValue ? Option.Value.UnPack() : null);
		_o.EntityIds = new List<int>();
		for (int i = 0; i < EntityIdsLength; i++)
		{
			_o.EntityIds.Add(EntityIds(i));
		}
	}

	public static Offset<ICheckMonsterBattleAttribute> Pack(FlatBufferBuilder builder, ICheckMonsterBattleAttributeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IHealthAttributeToTarget> optionOffset = ((_o.Option == null) ? default(Offset<IHealthAttributeToTarget>) : IHealthAttributeToTarget.Pack(builder, _o.Option));
		VectorOffset entityIdsOffset = default;
		if (_o.EntityIds != null)
		{
			int[] data = _o.EntityIds.ToArray();
			entityIdsOffset = CreateEntityIdsVector(builder, data);
		}
		return CreateICheckMonsterBattleAttribute(builder, _o.Type, optionOffset, entityIdsOffset);
	}
}
