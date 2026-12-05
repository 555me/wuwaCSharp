using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStateHintComponent : IFlatbufferObject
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

	public int ActiveConditionsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IStateHintComponent GetRootAsIStateHintComponent(ByteBuffer _bb)
	{
		return GetRootAsIStateHintComponent(_bb, default);
	}

	public static IStateHintComponent GetRootAsIStateHintComponent(ByteBuffer _bb, IStateHintComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStateHintComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityStateCondition? ActiveConditions(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityStateCondition).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IStateHintComponent> CreateIStateHintComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset ActiveConditionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddActiveConditions(builder, ActiveConditionsOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIStateHintComponent(builder);
	}

	public static void StartIStateHintComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddActiveConditions(FlatBufferBuilder builder, VectorOffset activeConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, activeConditionsOffset.Value, 0);
	}

	public static VectorOffset CreateActiveConditionsVector(FlatBufferBuilder builder, Offset<IEntityStateCondition>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActiveConditionsVectorBlock(FlatBufferBuilder builder, Offset<IEntityStateCondition>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityStateCondition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActiveConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityStateCondition>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityStateCondition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActiveConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityStateCondition>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActiveConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IStateHintComponent> EndIStateHintComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStateHintComponent>(builder.EndTable());
	}

	public IStateHintComponentT UnPack()
	{
		IStateHintComponentT stateHintComponentT = new IStateHintComponentT();
		UnPackTo(stateHintComponentT);
		return stateHintComponentT;
	}

	public void UnPackTo(IStateHintComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.ActiveConditions = new List<IEntityStateConditionT>();
		for (int i = 0; i < ActiveConditionsLength; i++)
		{
			_o.ActiveConditions.Add(ActiveConditions(i).HasValue ? ActiveConditions(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IStateHintComponent> Pack(FlatBufferBuilder builder, IStateHintComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset activeConditionsOffset = default;
		if (_o.ActiveConditions != null)
		{
			Offset<IEntityStateCondition>[] array = new Offset<IEntityStateCondition>[_o.ActiveConditions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityStateCondition.Pack(builder, _o.ActiveConditions[i]);
			}
			activeConditionsOffset = CreateActiveConditionsVector(builder, array);
		}
		return CreateIStateHintComponent(builder, _o.Disabled, activeConditionsOffset, _o.NullMask);
	}
}
