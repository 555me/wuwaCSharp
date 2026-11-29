using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ITrafficMatchTargetByEntityLogic : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrafficMatchTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrafficMatchTargetType.MatchByEntityLogic;
			}
			return (ETrafficMatchTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityLogicTypesLength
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

	public static ITrafficMatchTargetByEntityLogic GetRootAsITrafficMatchTargetByEntityLogic(ByteBuffer _bb)
	{
		return GetRootAsITrafficMatchTargetByEntityLogic(_bb, default);
	}

	public static ITrafficMatchTargetByEntityLogic GetRootAsITrafficMatchTargetByEntityLogic(ByteBuffer _bb, ITrafficMatchTargetByEntityLogic obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrafficMatchTargetByEntityLogic __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public EEntityLogic EntityLogicTypes(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return EEntityLogic.Item;
		}
		return (EEntityLogic)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EEntityLogic> GetEntityLogicTypesBytes()
	{
		return __p.__vector_as_span<EEntityLogic>(6, 1);
	}

	public EEntityLogic[] GetEntityLogicTypesArray()
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EEntityLogic[] array = new EEntityLogic[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EEntityLogic)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<ITrafficMatchTargetByEntityLogic> CreateITrafficMatchTargetByEntityLogic(FlatBufferBuilder builder, ETrafficMatchTargetType Type = ETrafficMatchTargetType.MatchByEntityLogic, VectorOffset EntityLogicTypesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntityLogicTypes(builder, EntityLogicTypesOffset);
		AddType(builder, Type);
		return EndITrafficMatchTargetByEntityLogic(builder);
	}

	public static void StartITrafficMatchTargetByEntityLogic(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETrafficMatchTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityLogicTypes(FlatBufferBuilder builder, VectorOffset entityLogicTypesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, entityLogicTypesOffset.Value, 0);
	}

	public static VectorOffset CreateEntityLogicTypesVector(FlatBufferBuilder builder, EEntityLogic[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityLogicTypesVectorBlock(FlatBufferBuilder builder, EEntityLogic[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EEntityLogic>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityLogicTypesVectorBlock(FlatBufferBuilder builder, ArraySegment<EEntityLogic> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EEntityLogic>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityLogicTypesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EEntityLogic>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityLogicTypesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static Offset<ITrafficMatchTargetByEntityLogic> EndITrafficMatchTargetByEntityLogic(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrafficMatchTargetByEntityLogic>(builder.EndTable());
	}

	public ITrafficMatchTargetByEntityLogicT UnPack()
	{
		ITrafficMatchTargetByEntityLogicT trafficMatchTargetByEntityLogicT = new ITrafficMatchTargetByEntityLogicT();
		UnPackTo(trafficMatchTargetByEntityLogicT);
		return trafficMatchTargetByEntityLogicT;
	}

	public void UnPackTo(ITrafficMatchTargetByEntityLogicT _o)
	{
		_o.Type = Type;
		_o.EntityLogicTypes = new List<EEntityLogic>();
		for (int i = 0; i < EntityLogicTypesLength; i++)
		{
			_o.EntityLogicTypes.Add(EntityLogicTypes(i));
		}
	}

	public static Offset<ITrafficMatchTargetByEntityLogic> Pack(FlatBufferBuilder builder, ITrafficMatchTargetByEntityLogicT _o)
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
		VectorOffset entityLogicTypesOffset = default;
		if (_o.EntityLogicTypes != null)
		{
			EEntityLogic[] data = _o.EntityLogicTypes.ToArray();
			entityLogicTypesOffset = CreateEntityLogicTypesVector(builder, data);
		}
		return CreateITrafficMatchTargetByEntityLogic(builder, _o.Type, entityLogicTypesOffset);
	}
}
