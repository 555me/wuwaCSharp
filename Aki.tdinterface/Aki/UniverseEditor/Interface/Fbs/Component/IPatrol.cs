using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPatrol : IFlatbufferObject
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

	public int SplineEntityId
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

	public int SplineEntityIdsLength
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

	public int ActionsLength
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IPatrol GetRootAsIPatrol(ByteBuffer _bb)
	{
		return GetRootAsIPatrol(_bb, default);
	}

	public static IPatrol GetRootAsIPatrol(ByteBuffer _bb, IPatrol obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPatrol __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int SplineEntityIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSplineEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetSplineEntityIdsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public IPatrolAction? Actions(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IPatrolAction).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPatrol> CreateIPatrol(FlatBufferBuilder builder, bool Disabled = false, int SplineEntityId = 0, VectorOffset SplineEntityIdsOffset = default(VectorOffset), bool IsCircle = false, VectorOffset ActionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddActions(builder, ActionsOffset);
		AddSplineEntityIds(builder, SplineEntityIdsOffset);
		AddSplineEntityId(builder, SplineEntityId);
		AddNullMask(builder, NullMask);
		AddIsCircle(builder, IsCircle);
		AddDisabled(builder, Disabled);
		return EndIPatrol(builder);
	}

	public static void StartIPatrol(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(1, splineEntityId, 0);
	}

	public static void AddSplineEntityIds(FlatBufferBuilder builder, VectorOffset splineEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, splineEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateSplineEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSplineEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSplineEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSplineEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSplineEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsCircle(FlatBufferBuilder builder, bool isCircle)
	{
		builder.AddBool(3, isCircle, false);
	}

	public static void AddActions(FlatBufferBuilder builder, VectorOffset actionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, actionsOffset.Value, 0);
	}

	public static VectorOffset CreateActionsVector(FlatBufferBuilder builder, Offset<IPatrolAction>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, Offset<IPatrolAction>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPatrolAction>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPatrolAction>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPatrolAction>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPatrolAction>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IPatrol> EndIPatrol(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPatrol>(builder.EndTable());
	}

	public IPatrolT UnPack()
	{
		IPatrolT patrolT = new IPatrolT();
		UnPackTo(patrolT);
		return patrolT;
	}

	public void UnPackTo(IPatrolT _o)
	{
		_o.Disabled = Disabled;
		_o.SplineEntityId = SplineEntityId;
		_o.SplineEntityIds = new List<int>();
		for (int i = 0; i < SplineEntityIdsLength; i++)
		{
			_o.SplineEntityIds.Add(SplineEntityIds(i));
		}
		_o.IsCircle = IsCircle;
		_o.Actions = new List<IPatrolActionT>();
		for (int j = 0; j < ActionsLength; j++)
		{
			_o.Actions.Add(Actions(j).HasValue ? Actions(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IPatrol> Pack(FlatBufferBuilder builder, IPatrolT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset splineEntityIdsOffset = default;
		if (_o.SplineEntityIds != null)
		{
			int[] data = _o.SplineEntityIds.ToArray();
			splineEntityIdsOffset = CreateSplineEntityIdsVector(builder, data);
		}
		VectorOffset actionsOffset = default;
		if (_o.Actions != null)
		{
			Offset<IPatrolAction>[] array = new Offset<IPatrolAction>[_o.Actions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPatrolAction.Pack(builder, _o.Actions[i]);
			}
			actionsOffset = CreateActionsVector(builder, array);
		}
		return CreateIPatrol(builder, _o.Disabled, _o.SplineEntityId, splineEntityIdsOffset, _o.IsCircle, actionsOffset, _o.NullMask);
	}
}
