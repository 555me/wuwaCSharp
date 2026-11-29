using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IThrowFollowShooterInteractConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Radius
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int MatchIdsLength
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

	public IVectorInfo? Offset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ArrivedConditionActionsLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int LeavedConditionActionsLength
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

	public static IThrowFollowShooterInteractConfig GetRootAsIThrowFollowShooterInteractConfig(ByteBuffer _bb)
	{
		return GetRootAsIThrowFollowShooterInteractConfig(_bb, default);
	}

	public static IThrowFollowShooterInteractConfig GetRootAsIThrowFollowShooterInteractConfig(ByteBuffer _bb, IThrowFollowShooterInteractConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IThrowFollowShooterInteractConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int MatchIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMatchIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetMatchIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public IConditionAction? ArrivedConditionActions(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionAction).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IConditionAction? LeavedConditionActions(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionAction).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IThrowFollowShooterInteractConfig> CreateIThrowFollowShooterInteractConfig(FlatBufferBuilder builder, float Radius = 0f, VectorOffset MatchIdsOffset = default(VectorOffset), Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>), VectorOffset ArrivedConditionActionsOffset = default(VectorOffset), VectorOffset LeavedConditionActionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddLeavedConditionActions(builder, LeavedConditionActionsOffset);
		AddArrivedConditionActions(builder, ArrivedConditionActionsOffset);
		AddOffset(builder, OffsetOffset);
		AddMatchIds(builder, MatchIdsOffset);
		AddRadius(builder, Radius);
		AddNullMask(builder, NullMask);
		return EndIThrowFollowShooterInteractConfig(builder);
	}

	public static void StartIThrowFollowShooterInteractConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddRadius(FlatBufferBuilder builder, float radius)
	{
		builder.AddFloat(0, radius, 0.0);
	}

	public static void AddMatchIds(FlatBufferBuilder builder, VectorOffset matchIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, matchIdsOffset.Value, 0);
	}

	public static VectorOffset CreateMatchIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IVectorInfo> offsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, offsetOffset.Value, 0);
	}

	public static void AddArrivedConditionActions(FlatBufferBuilder builder, VectorOffset arrivedConditionActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, arrivedConditionActionsOffset.Value, 0);
	}

	public static VectorOffset CreateArrivedConditionActionsVector(FlatBufferBuilder builder, Offset<IConditionAction>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateArrivedConditionActionsVectorBlock(FlatBufferBuilder builder, Offset<IConditionAction>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConditionAction>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateArrivedConditionActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConditionAction>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConditionAction>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateArrivedConditionActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConditionAction>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartArrivedConditionActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddLeavedConditionActions(FlatBufferBuilder builder, VectorOffset leavedConditionActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, leavedConditionActionsOffset.Value, 0);
	}

	public static VectorOffset CreateLeavedConditionActionsVector(FlatBufferBuilder builder, Offset<IConditionAction>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLeavedConditionActionsVectorBlock(FlatBufferBuilder builder, Offset<IConditionAction>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConditionAction>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLeavedConditionActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConditionAction>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConditionAction>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLeavedConditionActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConditionAction>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLeavedConditionActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IThrowFollowShooterInteractConfig> EndIThrowFollowShooterInteractConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IThrowFollowShooterInteractConfig>(builder.EndTable());
	}

	public IThrowFollowShooterInteractConfigT UnPack()
	{
		IThrowFollowShooterInteractConfigT throwFollowShooterInteractConfigT = new IThrowFollowShooterInteractConfigT();
		UnPackTo(throwFollowShooterInteractConfigT);
		return throwFollowShooterInteractConfigT;
	}

	public void UnPackTo(IThrowFollowShooterInteractConfigT _o)
	{
		_o.Radius = Radius;
		_o.MatchIds = new List<int>();
		for (int i = 0; i < MatchIdsLength; i++)
		{
			_o.MatchIds.Add(MatchIds(i));
		}
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
		_o.ArrivedConditionActions = new List<IConditionActionT>();
		for (int j = 0; j < ArrivedConditionActionsLength; j++)
		{
			_o.ArrivedConditionActions.Add(ArrivedConditionActions(j).HasValue ? ArrivedConditionActions(j).Value.UnPack() : null);
		}
		_o.LeavedConditionActions = new List<IConditionActionT>();
		for (int k = 0; k < LeavedConditionActionsLength; k++)
		{
			_o.LeavedConditionActions.Add(LeavedConditionActions(k).HasValue ? LeavedConditionActions(k).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IThrowFollowShooterInteractConfig> Pack(FlatBufferBuilder builder, IThrowFollowShooterInteractConfigT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset matchIdsOffset = default;
		if (_o.MatchIds != null)
		{
			int[] data = _o.MatchIds.ToArray();
			matchIdsOffset = CreateMatchIdsVector(builder, data);
		}
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		VectorOffset arrivedConditionActionsOffset = default;
		if (_o.ArrivedConditionActions != null)
		{
			Offset<IConditionAction>[] array = new Offset<IConditionAction>[_o.ArrivedConditionActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IConditionAction.Pack(builder, _o.ArrivedConditionActions[i]);
			}
			arrivedConditionActionsOffset = CreateArrivedConditionActionsVector(builder, array);
		}
		VectorOffset leavedConditionActionsOffset = default;
		if (_o.LeavedConditionActions != null)
		{
			Offset<IConditionAction>[] array2 = new Offset<IConditionAction>[_o.LeavedConditionActions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IConditionAction.Pack(builder, _o.LeavedConditionActions[j]);
			}
			leavedConditionActionsOffset = CreateLeavedConditionActionsVector(builder, array2);
		}
		return CreateIThrowFollowShooterInteractConfig(builder, _o.Radius, matchIdsOffset, offsetOffset, arrivedConditionActionsOffset, leavedConditionActionsOffset, _o.NullMask);
	}
}
