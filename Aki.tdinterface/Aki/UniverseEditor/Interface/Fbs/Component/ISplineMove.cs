using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISplineMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int StateConditionsLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int Speed
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SplineEntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsCircle
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsLookDir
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

	public static ISplineMove GetRootAsISplineMove(ByteBuffer _bb)
	{
		return GetRootAsISplineMove(_bb, default);
	}

	public static ISplineMove GetRootAsISplineMove(ByteBuffer _bb, ISplineMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISplineMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityStateCondition? StateConditions(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityStateCondition).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISplineMove> CreateISplineMove(FlatBufferBuilder builder, VectorOffset StateConditionsOffset = default(VectorOffset), int Speed = 0, int SplineEntityId = 0, bool IsCircle = false, bool IsLookDir = false, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddSplineEntityId(builder, SplineEntityId);
		AddSpeed(builder, Speed);
		AddStateConditions(builder, StateConditionsOffset);
		AddNullMask(builder, NullMask);
		AddIsLookDir(builder, IsLookDir);
		AddIsCircle(builder, IsCircle);
		return EndISplineMove(builder);
	}

	public static void StartISplineMove(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddStateConditions(FlatBufferBuilder builder, VectorOffset stateConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, stateConditionsOffset.Value, 0);
	}

	public static VectorOffset CreateStateConditionsVector(FlatBufferBuilder builder, Offset<IEntityStateCondition>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStateConditionsVectorBlock(FlatBufferBuilder builder, Offset<IEntityStateCondition>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityStateCondition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityStateCondition>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityStateCondition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityStateCondition>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStateConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSpeed(FlatBufferBuilder builder, int speed)
	{
		builder.AddInt(1, speed, 0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(2, splineEntityId, 0);
	}

	public static void AddIsCircle(FlatBufferBuilder builder, bool isCircle)
	{
		builder.AddBool(3, isCircle, false);
	}

	public static void AddIsLookDir(FlatBufferBuilder builder, bool isLookDir)
	{
		builder.AddBool(4, isLookDir, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ISplineMove> EndISplineMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISplineMove>(builder.EndTable());
	}

	public ISplineMoveT UnPack()
	{
		ISplineMoveT splineMoveT = new ISplineMoveT();
		UnPackTo(splineMoveT);
		return splineMoveT;
	}

	public void UnPackTo(ISplineMoveT _o)
	{
		_o.StateConditions = new List<IEntityStateConditionT>();
		for (int i = 0; i < StateConditionsLength; i++)
		{
			_o.StateConditions.Add(StateConditions(i).HasValue ? StateConditions(i).Value.UnPack() : null);
		}
		_o.Speed = Speed;
		_o.SplineEntityId = SplineEntityId;
		_o.IsCircle = IsCircle;
		_o.IsLookDir = IsLookDir;
		_o.NullMask = NullMask;
	}

	public static Offset<ISplineMove> Pack(FlatBufferBuilder builder, ISplineMoveT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset stateConditionsOffset = default;
		if (_o.StateConditions != null)
		{
			Offset<IEntityStateCondition>[] array = new Offset<IEntityStateCondition>[_o.StateConditions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityStateCondition.Pack(builder, _o.StateConditions[i]);
			}
			stateConditionsOffset = CreateStateConditionsVector(builder, array);
		}
		return CreateISplineMove(builder, stateConditionsOffset, _o.Speed, _o.SplineEntityId, _o.IsCircle, _o.IsLookDir, _o.NullMask);
	}
}
