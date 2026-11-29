using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IMechaTrackScoreMechanismState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMechaTrackScoreDetectionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMechaTrackScoreDetectionType.StuntAction;
			}
			return (EMechaTrackScoreDetectionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MechanismStateTypesLength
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

	public static IMechaTrackScoreMechanismState GetRootAsIMechaTrackScoreMechanismState(ByteBuffer _bb)
	{
		return GetRootAsIMechaTrackScoreMechanismState(_bb, default);
	}

	public static IMechaTrackScoreMechanismState GetRootAsIMechaTrackScoreMechanismState(ByteBuffer _bb, IMechaTrackScoreMechanismState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechaTrackScoreMechanismState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IMechaTrackScoreMechanismStateType? MechanismStateTypes(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IMechaTrackScoreMechanismStateType).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IMechaTrackScoreMechanismState> CreateIMechaTrackScoreMechanismState(FlatBufferBuilder builder, EMechaTrackScoreDetectionType Type = EMechaTrackScoreDetectionType.StuntAction, VectorOffset MechanismStateTypesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMechanismStateTypes(builder, MechanismStateTypesOffset);
		AddType(builder, Type);
		return EndIMechaTrackScoreMechanismState(builder);
	}

	public static void StartIMechaTrackScoreMechanismState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EMechaTrackScoreDetectionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMechanismStateTypes(FlatBufferBuilder builder, VectorOffset mechanismStateTypesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, mechanismStateTypesOffset.Value, 0);
	}

	public static VectorOffset CreateMechanismStateTypesVector(FlatBufferBuilder builder, Offset<IMechaTrackScoreMechanismStateType>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMechanismStateTypesVectorBlock(FlatBufferBuilder builder, Offset<IMechaTrackScoreMechanismStateType>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IMechaTrackScoreMechanismStateType>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMechanismStateTypesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IMechaTrackScoreMechanismStateType>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IMechaTrackScoreMechanismStateType>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMechanismStateTypesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IMechaTrackScoreMechanismStateType>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMechanismStateTypesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IMechaTrackScoreMechanismState> EndIMechaTrackScoreMechanismState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechaTrackScoreMechanismState>(builder.EndTable());
	}

	public IMechaTrackScoreMechanismStateT UnPack()
	{
		IMechaTrackScoreMechanismStateT mechaTrackScoreMechanismStateT = new IMechaTrackScoreMechanismStateT();
		UnPackTo(mechaTrackScoreMechanismStateT);
		return mechaTrackScoreMechanismStateT;
	}

	public void UnPackTo(IMechaTrackScoreMechanismStateT _o)
	{
		_o.Type = Type;
		_o.MechanismStateTypes = new List<IMechaTrackScoreMechanismStateTypeT>();
		for (int i = 0; i < MechanismStateTypesLength; i++)
		{
			_o.MechanismStateTypes.Add(MechanismStateTypes(i).HasValue ? MechanismStateTypes(i).Value.UnPack() : null);
		}
	}

	public static Offset<IMechaTrackScoreMechanismState> Pack(FlatBufferBuilder builder, IMechaTrackScoreMechanismStateT _o)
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
		VectorOffset mechanismStateTypesOffset = default;
		if (_o.MechanismStateTypes != null)
		{
			Offset<IMechaTrackScoreMechanismStateType>[] array = new Offset<IMechaTrackScoreMechanismStateType>[_o.MechanismStateTypes.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IMechaTrackScoreMechanismStateType.Pack(builder, _o.MechanismStateTypes[i]);
			}
			mechanismStateTypesOffset = CreateMechanismStateTypesVector(builder, array);
		}
		return CreateIMechaTrackScoreMechanismState(builder, _o.Type, mechanismStateTypesOffset);
	}
}
