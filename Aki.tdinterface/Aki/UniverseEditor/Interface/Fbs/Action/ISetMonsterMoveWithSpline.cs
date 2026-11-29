using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetMonsterMoveWithSpline : IFlatbufferObject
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

	public int MoveSplineConfigsLength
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

	public static ISetMonsterMoveWithSpline GetRootAsISetMonsterMoveWithSpline(ByteBuffer _bb)
	{
		return GetRootAsISetMonsterMoveWithSpline(_bb, default);
	}

	public static ISetMonsterMoveWithSpline GetRootAsISetMonsterMoveWithSpline(ByteBuffer _bb, ISetMonsterMoveWithSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetMonsterMoveWithSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IMonsterMoveSplineConfig? MoveSplineConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IMonsterMoveSplineConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISetMonsterMoveWithSpline> CreateISetMonsterMoveWithSpline(FlatBufferBuilder builder, EExecBattleActionType Type = EExecBattleActionType.SetBattleTags, VectorOffset MoveSplineConfigsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMoveSplineConfigs(builder, MoveSplineConfigsOffset);
		AddType(builder, Type);
		return EndISetMonsterMoveWithSpline(builder);
	}

	public static void StartISetMonsterMoveWithSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EExecBattleActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMoveSplineConfigs(FlatBufferBuilder builder, VectorOffset moveSplineConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, moveSplineConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateMoveSplineConfigsVector(FlatBufferBuilder builder, Offset<IMonsterMoveSplineConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMoveSplineConfigsVectorBlock(FlatBufferBuilder builder, Offset<IMonsterMoveSplineConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IMonsterMoveSplineConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMoveSplineConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IMonsterMoveSplineConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IMonsterMoveSplineConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMoveSplineConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IMonsterMoveSplineConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMoveSplineConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISetMonsterMoveWithSpline> EndISetMonsterMoveWithSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetMonsterMoveWithSpline>(builder.EndTable());
	}

	public ISetMonsterMoveWithSplineT UnPack()
	{
		ISetMonsterMoveWithSplineT setMonsterMoveWithSplineT = new ISetMonsterMoveWithSplineT();
		UnPackTo(setMonsterMoveWithSplineT);
		return setMonsterMoveWithSplineT;
	}

	public void UnPackTo(ISetMonsterMoveWithSplineT _o)
	{
		_o.Type = Type;
		_o.MoveSplineConfigs = new List<IMonsterMoveSplineConfigT>();
		for (int i = 0; i < MoveSplineConfigsLength; i++)
		{
			_o.MoveSplineConfigs.Add(MoveSplineConfigs(i).HasValue ? MoveSplineConfigs(i).Value.UnPack() : null);
		}
	}

	public static Offset<ISetMonsterMoveWithSpline> Pack(FlatBufferBuilder builder, ISetMonsterMoveWithSplineT _o)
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
		VectorOffset moveSplineConfigsOffset = default;
		if (_o.MoveSplineConfigs != null)
		{
			Offset<IMonsterMoveSplineConfig>[] array = new Offset<IMonsterMoveSplineConfig>[_o.MoveSplineConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IMonsterMoveSplineConfig.Pack(builder, _o.MoveSplineConfigs[i]);
			}
			moveSplineConfigsOffset = CreateMoveSplineConfigsVector(builder, array);
		}
		return CreateISetMonsterMoveWithSpline(builder, _o.Type, moveSplineConfigsOffset);
	}
}
