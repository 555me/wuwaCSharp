using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IClientConditionListenerComponent : IFlatbufferObject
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

	public static IClientConditionListenerComponent GetRootAsIClientConditionListenerComponent(ByteBuffer _bb)
	{
		return GetRootAsIClientConditionListenerComponent(_bb, default);
	}

	public static IClientConditionListenerComponent GetRootAsIClientConditionListenerComponent(ByteBuffer _bb, IClientConditionListenerComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientConditionListenerComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IClientConditionListener? Listeners(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IClientConditionListener).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IClientConditionListenerComponent> CreateIClientConditionListenerComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset ListenersOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddListeners(builder, ListenersOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIClientConditionListenerComponent(builder);
	}

	public static void StartIClientConditionListenerComponent(FlatBufferBuilder builder)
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

	public static VectorOffset CreateListenersVector(FlatBufferBuilder builder, Offset<IClientConditionListener>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateListenersVectorBlock(FlatBufferBuilder builder, Offset<IClientConditionListener>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IClientConditionListener>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateListenersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IClientConditionListener>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IClientConditionListener>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateListenersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IClientConditionListener>>(dataPtr, sizeInBytes);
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

	public static Offset<IClientConditionListenerComponent> EndIClientConditionListenerComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientConditionListenerComponent>(builder.EndTable());
	}

	public IClientConditionListenerComponentT UnPack()
	{
		IClientConditionListenerComponentT clientConditionListenerComponentT = new IClientConditionListenerComponentT();
		UnPackTo(clientConditionListenerComponentT);
		return clientConditionListenerComponentT;
	}

	public void UnPackTo(IClientConditionListenerComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Listeners = new List<IClientConditionListenerT>();
		for (int i = 0; i < ListenersLength; i++)
		{
			_o.Listeners.Add(Listeners(i).HasValue ? Listeners(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IClientConditionListenerComponent> Pack(FlatBufferBuilder builder, IClientConditionListenerComponentT _o)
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
			Offset<IClientConditionListener>[] array = new Offset<IClientConditionListener>[_o.Listeners.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IClientConditionListener.Pack(builder, _o.Listeners[i]);
			}
			listenersOffset = CreateListenersVector(builder, array);
		}
		return CreateIClientConditionListenerComponent(builder, _o.Disabled, listenersOffset, _o.NullMask);
	}
}
