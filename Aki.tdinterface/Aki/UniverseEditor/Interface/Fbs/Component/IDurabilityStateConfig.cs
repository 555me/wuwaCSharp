using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDurabilityStateConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool NonDestructable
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

	public int DurabilityStatesLength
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

	public static IDurabilityStateConfig GetRootAsIDurabilityStateConfig(ByteBuffer _bb)
	{
		return GetRootAsIDurabilityStateConfig(_bb, default);
	}

	public static IDurabilityStateConfig GetRootAsIDurabilityStateConfig(ByteBuffer _bb, IDurabilityStateConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDurabilityStateConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IDurabilityState? DurabilityStates(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IDurabilityState).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IDurabilityStateConfig> CreateIDurabilityStateConfig(FlatBufferBuilder builder, bool NonDestructable = false, VectorOffset DurabilityStatesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDurabilityStates(builder, DurabilityStatesOffset);
		AddNullMask(builder, NullMask);
		AddNonDestructable(builder, NonDestructable);
		return EndIDurabilityStateConfig(builder);
	}

	public static void StartIDurabilityStateConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddNonDestructable(FlatBufferBuilder builder, bool nonDestructable)
	{
		builder.AddBool(0, nonDestructable, false);
	}

	public static void AddDurabilityStates(FlatBufferBuilder builder, VectorOffset durabilityStatesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, durabilityStatesOffset.Value, 0);
	}

	public static VectorOffset CreateDurabilityStatesVector(FlatBufferBuilder builder, Offset<IDurabilityState>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDurabilityStatesVectorBlock(FlatBufferBuilder builder, Offset<IDurabilityState>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDurabilityState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDurabilityStatesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDurabilityState>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDurabilityState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDurabilityStatesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDurabilityState>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDurabilityStatesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IDurabilityStateConfig> EndIDurabilityStateConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDurabilityStateConfig>(builder.EndTable());
	}

	public IDurabilityStateConfigT UnPack()
	{
		IDurabilityStateConfigT durabilityStateConfigT = new IDurabilityStateConfigT();
		UnPackTo(durabilityStateConfigT);
		return durabilityStateConfigT;
	}

	public void UnPackTo(IDurabilityStateConfigT _o)
	{
		_o.NonDestructable = NonDestructable;
		_o.DurabilityStates = new List<IDurabilityStateT>();
		for (int i = 0; i < DurabilityStatesLength; i++)
		{
			_o.DurabilityStates.Add(DurabilityStates(i).HasValue ? DurabilityStates(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IDurabilityStateConfig> Pack(FlatBufferBuilder builder, IDurabilityStateConfigT _o)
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
		VectorOffset durabilityStatesOffset = default;
		if (_o.DurabilityStates != null)
		{
			Offset<IDurabilityState>[] array = new Offset<IDurabilityState>[_o.DurabilityStates.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDurabilityState.Pack(builder, _o.DurabilityStates[i]);
			}
			durabilityStatesOffset = CreateDurabilityStatesVector(builder, array);
		}
		return CreateIDurabilityStateConfig(builder, _o.NonDestructable, durabilityStatesOffset, _o.NullMask);
	}
}
