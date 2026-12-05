using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConditionListenerComponent : IFlatbufferObject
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

	public int ListenersLength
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

	public static IConditionListenerComponent GetRootAsIConditionListenerComponent(ByteBuffer _bb)
	{
		return GetRootAsIConditionListenerComponent(_bb, default);
	}

	public static IConditionListenerComponent GetRootAsIConditionListenerComponent(ByteBuffer _bb, IConditionListenerComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConditionListenerComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ICondtionListener? Listeners(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ICondtionListener).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IConditionListenerComponent> CreateIConditionListenerComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset ListenersOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddListeners(builder, ListenersOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIConditionListenerComponent(builder);
	}

	public static void StartIConditionListenerComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddListeners(FlatBufferBuilder builder, VectorOffset listenersOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, listenersOffset.Value, 0);
	}

	public static VectorOffset CreateListenersVector(FlatBufferBuilder builder, Offset<ICondtionListener>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateListenersVectorBlock(FlatBufferBuilder builder, Offset<ICondtionListener>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICondtionListener>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateListenersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICondtionListener>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICondtionListener>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateListenersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICondtionListener>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartListenersVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IConditionListenerComponent> EndIConditionListenerComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConditionListenerComponent>(builder.EndTable());
	}

	public IConditionListenerComponentT UnPack()
	{
		IConditionListenerComponentT conditionListenerComponentT = new IConditionListenerComponentT();
		UnPackTo(conditionListenerComponentT);
		return conditionListenerComponentT;
	}

	public void UnPackTo(IConditionListenerComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Listeners = new List<ICondtionListenerT>();
		for (int i = 0; i < ListenersLength; i++)
		{
			_o.Listeners.Add(Listeners(i).HasValue ? Listeners(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IConditionListenerComponent> Pack(FlatBufferBuilder builder, IConditionListenerComponentT _o)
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
		VectorOffset listenersOffset = default;
		if (_o.Listeners != null)
		{
			Offset<ICondtionListener>[] array = new Offset<ICondtionListener>[_o.Listeners.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ICondtionListener.Pack(builder, _o.Listeners[i]);
			}
			listenersOffset = CreateListenersVector(builder, array);
		}
		return CreateIConditionListenerComponent(builder, _o.Disabled, listenersOffset, _o.NullMask);
	}
}
