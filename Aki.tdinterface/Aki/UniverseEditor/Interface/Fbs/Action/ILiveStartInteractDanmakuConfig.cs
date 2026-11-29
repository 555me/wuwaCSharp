using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveStartInteractDanmakuConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiveDanmakuOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiveDanmakuOperationType.Load;
			}
			return (ELiveDanmakuOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ListenerGroupsLength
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

	public static ILiveStartInteractDanmakuConfig GetRootAsILiveStartInteractDanmakuConfig(ByteBuffer _bb)
	{
		return GetRootAsILiveStartInteractDanmakuConfig(_bb, default);
	}

	public static ILiveStartInteractDanmakuConfig GetRootAsILiveStartInteractDanmakuConfig(ByteBuffer _bb, ILiveStartInteractDanmakuConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveStartInteractDanmakuConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ILiveInteractDanmakuListenerGroup? ListenerGroups(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ILiveInteractDanmakuListenerGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILiveStartInteractDanmakuConfig> CreateILiveStartInteractDanmakuConfig(FlatBufferBuilder builder, ELiveDanmakuOperationType Type = ELiveDanmakuOperationType.Load, VectorOffset ListenerGroupsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddListenerGroups(builder, ListenerGroupsOffset);
		AddType(builder, Type);
		return EndILiveStartInteractDanmakuConfig(builder);
	}

	public static void StartILiveStartInteractDanmakuConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELiveDanmakuOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddListenerGroups(FlatBufferBuilder builder, VectorOffset listenerGroupsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, listenerGroupsOffset.Value, 0);
	}

	public static VectorOffset CreateListenerGroupsVector(FlatBufferBuilder builder, Offset<ILiveInteractDanmakuListenerGroup>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateListenerGroupsVectorBlock(FlatBufferBuilder builder, Offset<ILiveInteractDanmakuListenerGroup>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ILiveInteractDanmakuListenerGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateListenerGroupsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ILiveInteractDanmakuListenerGroup>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ILiveInteractDanmakuListenerGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateListenerGroupsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ILiveInteractDanmakuListenerGroup>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartListenerGroupsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ILiveStartInteractDanmakuConfig> EndILiveStartInteractDanmakuConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveStartInteractDanmakuConfig>(builder.EndTable());
	}

	public ILiveStartInteractDanmakuConfigT UnPack()
	{
		ILiveStartInteractDanmakuConfigT liveStartInteractDanmakuConfigT = new ILiveStartInteractDanmakuConfigT();
		UnPackTo(liveStartInteractDanmakuConfigT);
		return liveStartInteractDanmakuConfigT;
	}

	public void UnPackTo(ILiveStartInteractDanmakuConfigT _o)
	{
		_o.Type = Type;
		_o.ListenerGroups = new List<ILiveInteractDanmakuListenerGroupT>();
		for (int i = 0; i < ListenerGroupsLength; i++)
		{
			_o.ListenerGroups.Add(ListenerGroups(i).HasValue ? ListenerGroups(i).Value.UnPack() : null);
		}
	}

	public static Offset<ILiveStartInteractDanmakuConfig> Pack(FlatBufferBuilder builder, ILiveStartInteractDanmakuConfigT _o)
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
		VectorOffset listenerGroupsOffset = default;
		if (_o.ListenerGroups != null)
		{
			Offset<ILiveInteractDanmakuListenerGroup>[] array = new Offset<ILiveInteractDanmakuListenerGroup>[_o.ListenerGroups.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ILiveInteractDanmakuListenerGroup.Pack(builder, _o.ListenerGroups[i]);
			}
			listenerGroupsOffset = CreateListenerGroupsVector(builder, array);
		}
		return CreateILiveStartInteractDanmakuConfig(builder, _o.Type, listenerGroupsOffset);
	}
}
