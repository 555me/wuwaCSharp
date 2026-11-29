using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExitMonsterMoveWithSpline : IFlatbufferObject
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

	public int TargetEntitiesLength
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

	public static IExitMonsterMoveWithSpline GetRootAsIExitMonsterMoveWithSpline(ByteBuffer _bb)
	{
		return GetRootAsIExitMonsterMoveWithSpline(_bb, default);
	}

	public static IExitMonsterMoveWithSpline GetRootAsIExitMonsterMoveWithSpline(ByteBuffer _bb, IExitMonsterMoveWithSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExitMonsterMoveWithSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int TargetEntities(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTargetEntitiesBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetTargetEntitiesArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IExitMonsterMoveWithSpline> CreateIExitMonsterMoveWithSpline(FlatBufferBuilder builder, EExecBattleActionType Type = EExecBattleActionType.SetBattleTags, VectorOffset TargetEntitiesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTargetEntities(builder, TargetEntitiesOffset);
		AddType(builder, Type);
		return EndIExitMonsterMoveWithSpline(builder);
	}

	public static void StartIExitMonsterMoveWithSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EExecBattleActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetEntities(FlatBufferBuilder builder, VectorOffset targetEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, targetEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateTargetEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTargetEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IExitMonsterMoveWithSpline> EndIExitMonsterMoveWithSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExitMonsterMoveWithSpline>(builder.EndTable());
	}

	public IExitMonsterMoveWithSplineT UnPack()
	{
		IExitMonsterMoveWithSplineT exitMonsterMoveWithSplineT = new IExitMonsterMoveWithSplineT();
		UnPackTo(exitMonsterMoveWithSplineT);
		return exitMonsterMoveWithSplineT;
	}

	public void UnPackTo(IExitMonsterMoveWithSplineT _o)
	{
		_o.Type = Type;
		_o.TargetEntities = new List<int>();
		for (int i = 0; i < TargetEntitiesLength; i++)
		{
			_o.TargetEntities.Add(TargetEntities(i));
		}
	}

	public static Offset<IExitMonsterMoveWithSpline> Pack(FlatBufferBuilder builder, IExitMonsterMoveWithSplineT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset targetEntitiesOffset = default;
		if (_o.TargetEntities != null)
		{
			int[] data = _o.TargetEntities.ToArray();
			targetEntitiesOffset = CreateTargetEntitiesVector(builder, data);
		}
		return CreateIExitMonsterMoveWithSpline(builder, _o.Type, targetEntitiesOffset);
	}
}
