using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConveyorBeltComponent : IFlatbufferObject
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

	public int StateGroupsLength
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

	public static IConveyorBeltComponent GetRootAsIConveyorBeltComponent(ByteBuffer _bb)
	{
		return GetRootAsIConveyorBeltComponent(_bb, default);
	}

	public static IConveyorBeltComponent GetRootAsIConveyorBeltComponent(ByteBuffer _bb, IConveyorBeltComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConveyorBeltComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IConveyorBeltState? StateGroups(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IConveyorBeltState).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IConveyorBeltComponent> CreateIConveyorBeltComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset StateGroupsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddStateGroups(builder, StateGroupsOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIConveyorBeltComponent(builder);
	}

	public static void StartIConveyorBeltComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddStateGroups(FlatBufferBuilder builder, VectorOffset stateGroupsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, stateGroupsOffset.Value, 0);
	}

	public static VectorOffset CreateStateGroupsVector(FlatBufferBuilder builder, Offset<IConveyorBeltState>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStateGroupsVectorBlock(FlatBufferBuilder builder, Offset<IConveyorBeltState>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConveyorBeltState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateGroupsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConveyorBeltState>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConveyorBeltState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateGroupsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConveyorBeltState>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStateGroupsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IConveyorBeltComponent> EndIConveyorBeltComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConveyorBeltComponent>(builder.EndTable());
	}

	public IConveyorBeltComponentT UnPack()
	{
		IConveyorBeltComponentT conveyorBeltComponentT = new IConveyorBeltComponentT();
		UnPackTo(conveyorBeltComponentT);
		return conveyorBeltComponentT;
	}

	public void UnPackTo(IConveyorBeltComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.StateGroups = new List<IConveyorBeltStateT>();
		for (int i = 0; i < StateGroupsLength; i++)
		{
			_o.StateGroups.Add(StateGroups(i).HasValue ? StateGroups(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IConveyorBeltComponent> Pack(FlatBufferBuilder builder, IConveyorBeltComponentT _o)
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
		VectorOffset stateGroupsOffset = default;
		if (_o.StateGroups != null)
		{
			Offset<IConveyorBeltState>[] array = new Offset<IConveyorBeltState>[_o.StateGroups.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IConveyorBeltState.Pack(builder, _o.StateGroups[i]);
			}
			stateGroupsOffset = CreateStateGroupsVector(builder, array);
		}
		return CreateIConveyorBeltComponent(builder, _o.Disabled, stateGroupsOffset, _o.NullMask);
	}
}
