using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPatrolPositionRefreshConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TriggerConditionsTypeLength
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

	public int TriggerConditionsLength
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

	public IPatrolPositionRefreshAtNearestSplinePointToPlayer? Refresh
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPatrolPositionRefreshAtNearestSplinePointToPlayer).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPatrolPositionRefreshConfig GetRootAsIPatrolPositionRefreshConfig(ByteBuffer _bb)
	{
		return GetRootAsIPatrolPositionRefreshConfig(_bb, default);
	}

	public static IPatrolPositionRefreshConfig GetRootAsIPatrolPositionRefreshConfig(ByteBuffer _bb, IPatrolPositionRefreshConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPatrolPositionRefreshConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TPatrolPositionRefreshTrigger TriggerConditionsType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TPatrolPositionRefreshTrigger.NONE;
		}
		return (TPatrolPositionRefreshTrigger)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TPatrolPositionRefreshTrigger> GetTriggerConditionsTypeBytes()
	{
		return __p.__vector_as_span<TPatrolPositionRefreshTrigger>(4, 1);
	}

	public TPatrolPositionRefreshTrigger[] GetTriggerConditionsTypeArray()
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TPatrolPositionRefreshTrigger[] array = new TPatrolPositionRefreshTrigger[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TPatrolPositionRefreshTrigger)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? TriggerConditions<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IPatrolPositionRefreshConfig> CreateIPatrolPositionRefreshConfig(FlatBufferBuilder builder, VectorOffset TriggerConditions_typeOffset = default(VectorOffset), VectorOffset TriggerConditionsOffset = default(VectorOffset), Offset<IPatrolPositionRefreshAtNearestSplinePointToPlayer> RefreshOffset = default(Offset<IPatrolPositionRefreshAtNearestSplinePointToPlayer>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRefresh(builder, RefreshOffset);
		AddTriggerConditions(builder, TriggerConditionsOffset);
		AddTriggerConditionsType(builder, TriggerConditions_typeOffset);
		return EndIPatrolPositionRefreshConfig(builder);
	}

	public static void StartIPatrolPositionRefreshConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddTriggerConditionsType(FlatBufferBuilder builder, VectorOffset triggerConditionsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, triggerConditionsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateTriggerConditionsTypeVector(FlatBufferBuilder builder, TPatrolPositionRefreshTrigger[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerConditionsTypeVectorBlock(FlatBufferBuilder builder, TPatrolPositionRefreshTrigger[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TPatrolPositionRefreshTrigger>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerConditionsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TPatrolPositionRefreshTrigger> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TPatrolPositionRefreshTrigger>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerConditionsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TPatrolPositionRefreshTrigger>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTriggerConditionsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddTriggerConditions(FlatBufferBuilder builder, VectorOffset triggerConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, triggerConditionsOffset.Value, 0);
	}

	public static VectorOffset CreateTriggerConditionsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerConditionsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTriggerConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRefresh(FlatBufferBuilder builder, Offset<IPatrolPositionRefreshAtNearestSplinePointToPlayer> refreshOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, refreshOffset.Value, 0);
	}

	public static Offset<IPatrolPositionRefreshConfig> EndIPatrolPositionRefreshConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPatrolPositionRefreshConfig>(builder.EndTable());
	}

	public IPatrolPositionRefreshConfigT UnPack()
	{
		IPatrolPositionRefreshConfigT patrolPositionRefreshConfigT = new IPatrolPositionRefreshConfigT();
		UnPackTo(patrolPositionRefreshConfigT);
		return patrolPositionRefreshConfigT;
	}

	public void UnPackTo(IPatrolPositionRefreshConfigT _o)
	{
		_o.TriggerConditions = new List<TPatrolPositionRefreshTriggerUnion>();
		for (int i = 0; i < TriggerConditionsLength; i++)
		{
			TPatrolPositionRefreshTriggerUnion tPatrolPositionRefreshTriggerUnion = new TPatrolPositionRefreshTriggerUnion();
			tPatrolPositionRefreshTriggerUnion.Type = TriggerConditionsType(i);
			switch (TriggerConditionsType(i))
			{
			case TPatrolPositionRefreshTrigger.IPatrolPositionRefreshOnEntityAwake:
				tPatrolPositionRefreshTriggerUnion.Value = (this.TriggerConditions<IPatrolPositionRefreshOnEntityAwake>(i).HasValue ? this.TriggerConditions<IPatrolPositionRefreshOnEntityAwake>(i).Value.UnPack() : null);
				break;
			case TPatrolPositionRefreshTrigger.IPatrolPositionRefreshOnEntityVisibilityShown:
				tPatrolPositionRefreshTriggerUnion.Value = (this.TriggerConditions<IPatrolPositionRefreshOnEntityVisibilityShown>(i).HasValue ? this.TriggerConditions<IPatrolPositionRefreshOnEntityVisibilityShown>(i).Value.UnPack() : null);
				break;
			}
			_o.TriggerConditions.Add(tPatrolPositionRefreshTriggerUnion);
		}
		_o.Refresh = (Refresh.HasValue ? Refresh.Value.UnPack() : null);
	}

	public static Offset<IPatrolPositionRefreshConfig> Pack(FlatBufferBuilder builder, IPatrolPositionRefreshConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset triggerConditions_typeOffset = default;
		if (_o.TriggerConditions != null)
		{
			TPatrolPositionRefreshTrigger[] array = new TPatrolPositionRefreshTrigger[_o.TriggerConditions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.TriggerConditions[i].Type;
			}
			triggerConditions_typeOffset = CreateTriggerConditionsTypeVector(builder, array);
		}
		VectorOffset triggerConditionsOffset = default;
		if (_o.TriggerConditions != null)
		{
			int[] array2 = new int[_o.TriggerConditions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TPatrolPositionRefreshTriggerUnion.Pack(builder, _o.TriggerConditions[j]);
			}
			triggerConditionsOffset = CreateTriggerConditionsVector(builder, array2);
		}
		Offset<IPatrolPositionRefreshAtNearestSplinePointToPlayer> refreshOffset = ((_o.Refresh == null) ? default(Offset<IPatrolPositionRefreshAtNearestSplinePointToPlayer>) : IPatrolPositionRefreshAtNearestSplinePointToPlayer.Pack(builder, _o.Refresh));
		return CreateIPatrolPositionRefreshConfig(builder, triggerConditions_typeOffset, triggerConditionsOffset, refreshOffset);
	}
}
