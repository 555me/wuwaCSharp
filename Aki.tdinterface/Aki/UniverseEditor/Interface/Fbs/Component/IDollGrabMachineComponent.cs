using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDollGrabMachineComponent : IFlatbufferObject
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

	public EDollGrabShowcaseBelongType BelongType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDollGrabShowcaseBelongType.LandOfXuanfang;
			}
			return (EDollGrabShowcaseBelongType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float TimeLimit
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float PlayCost
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int ItemsLength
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

	public IDollGrabInfiniteModeData? InfiniteModeData
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IDollGrabInfiniteModeData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string AkEvent
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IDollGrabMachineComponent GetRootAsIDollGrabMachineComponent(ByteBuffer _bb)
	{
		return GetRootAsIDollGrabMachineComponent(_bb, default);
	}

	public static IDollGrabMachineComponent GetRootAsIDollGrabMachineComponent(ByteBuffer _bb, IDollGrabMachineComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDollGrabMachineComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IDollGrabItem? Items(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IDollGrabItem).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetAkEventBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetAkEventArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public static Offset<IDollGrabMachineComponent> CreateIDollGrabMachineComponent(FlatBufferBuilder builder, bool Disabled = false, EDollGrabShowcaseBelongType BelongType = EDollGrabShowcaseBelongType.LandOfXuanfang, float TimeLimit = 0f, float PlayCost = 0f, VectorOffset ItemsOffset = default(VectorOffset), Offset<IDollGrabInfiniteModeData> InfiniteModeDataOffset = default(Offset<IDollGrabInfiniteModeData>), StringOffset AkEventOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddAkEvent(builder, AkEventOffset);
		AddInfiniteModeData(builder, InfiniteModeDataOffset);
		AddItems(builder, ItemsOffset);
		AddPlayCost(builder, PlayCost);
		AddTimeLimit(builder, TimeLimit);
		AddNullMask(builder, NullMask);
		AddBelongType(builder, BelongType);
		AddDisabled(builder, Disabled);
		return EndIDollGrabMachineComponent(builder);
	}

	public static void StartIDollGrabMachineComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddBelongType(FlatBufferBuilder builder, EDollGrabShowcaseBelongType belongType)
	{
		builder.AddByte(1, (byte)belongType, (byte)0);
	}

	public static void AddTimeLimit(FlatBufferBuilder builder, float timeLimit)
	{
		builder.AddFloat(2, timeLimit, 0.0);
	}

	public static void AddPlayCost(FlatBufferBuilder builder, float playCost)
	{
		builder.AddFloat(3, playCost, 0.0);
	}

	public static void AddItems(FlatBufferBuilder builder, VectorOffset itemsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, itemsOffset.Value, 0);
	}

	public static VectorOffset CreateItemsVector(FlatBufferBuilder builder, Offset<IDollGrabItem>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, Offset<IDollGrabItem>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDollGrabItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDollGrabItem>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDollGrabItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDollGrabItem>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartItemsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddInfiniteModeData(FlatBufferBuilder builder, Offset<IDollGrabInfiniteModeData> infiniteModeDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, infiniteModeDataOffset.Value, 0);
	}

	public static void AddAkEvent(FlatBufferBuilder builder, StringOffset akEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, akEventOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IDollGrabMachineComponent> EndIDollGrabMachineComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDollGrabMachineComponent>(builder.EndTable());
	}

	public IDollGrabMachineComponentT UnPack()
	{
		IDollGrabMachineComponentT dollGrabMachineComponentT = new IDollGrabMachineComponentT();
		UnPackTo(dollGrabMachineComponentT);
		return dollGrabMachineComponentT;
	}

	public void UnPackTo(IDollGrabMachineComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.BelongType = BelongType;
		_o.TimeLimit = TimeLimit;
		_o.PlayCost = PlayCost;
		_o.Items = new List<IDollGrabItemT>();
		for (int i = 0; i < ItemsLength; i++)
		{
			_o.Items.Add(Items(i).HasValue ? Items(i).Value.UnPack() : null);
		}
		_o.InfiniteModeData = (InfiniteModeData.HasValue ? InfiniteModeData.Value.UnPack() : null);
		_o.AkEvent = AkEvent;
		_o.NullMask = NullMask;
	}

	public static Offset<IDollGrabMachineComponent> Pack(FlatBufferBuilder builder, IDollGrabMachineComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset itemsOffset = default;
		if (_o.Items != null)
		{
			Offset<IDollGrabItem>[] array = new Offset<IDollGrabItem>[_o.Items.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDollGrabItem.Pack(builder, _o.Items[i]);
			}
			itemsOffset = CreateItemsVector(builder, array);
		}
		Offset<IDollGrabInfiniteModeData> infiniteModeDataOffset = ((_o.InfiniteModeData == null) ? default(Offset<IDollGrabInfiniteModeData>) : IDollGrabInfiniteModeData.Pack(builder, _o.InfiniteModeData));
		StringOffset akEventOffset = ((_o.AkEvent == null) ? default(StringOffset) : builder.CreateString(_o.AkEvent));
		return CreateIDollGrabMachineComponent(builder, _o.Disabled, _o.BelongType, _o.TimeLimit, _o.PlayCost, itemsOffset, infiniteModeDataOffset, akEventOffset, _o.NullMask);
	}
}
