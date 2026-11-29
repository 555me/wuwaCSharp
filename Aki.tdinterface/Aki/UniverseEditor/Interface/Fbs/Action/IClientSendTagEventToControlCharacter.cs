using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientSendTagEventToControlCharacter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExecClientBattleActionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExecClientBattleActionType.SendTagEventToControlCharacter;
			}
			return (EExecClientBattleActionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EventTagsLength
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

	public static IClientSendTagEventToControlCharacter GetRootAsIClientSendTagEventToControlCharacter(ByteBuffer _bb)
	{
		return GetRootAsIClientSendTagEventToControlCharacter(_bb, default);
	}

	public static IClientSendTagEventToControlCharacter GetRootAsIClientSendTagEventToControlCharacter(ByteBuffer _bb, IClientSendTagEventToControlCharacter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientSendTagEventToControlCharacter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string EventTags(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IClientSendTagEventToControlCharacter> CreateIClientSendTagEventToControlCharacter(FlatBufferBuilder builder, EExecClientBattleActionType Type = EExecClientBattleActionType.SendTagEventToControlCharacter, VectorOffset EventTagsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEventTags(builder, EventTagsOffset);
		AddType(builder, Type);
		return EndIClientSendTagEventToControlCharacter(builder);
	}

	public static void StartIClientSendTagEventToControlCharacter(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EExecClientBattleActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEventTags(FlatBufferBuilder builder, VectorOffset eventTagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, eventTagsOffset.Value, 0);
	}

	public static VectorOffset CreateEventTagsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEventTagsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEventTagsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEventTagsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEventTagsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IClientSendTagEventToControlCharacter> EndIClientSendTagEventToControlCharacter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientSendTagEventToControlCharacter>(builder.EndTable());
	}

	public IClientSendTagEventToControlCharacterT UnPack()
	{
		IClientSendTagEventToControlCharacterT clientSendTagEventToControlCharacterT = new IClientSendTagEventToControlCharacterT();
		UnPackTo(clientSendTagEventToControlCharacterT);
		return clientSendTagEventToControlCharacterT;
	}

	public void UnPackTo(IClientSendTagEventToControlCharacterT _o)
	{
		_o.Type = Type;
		_o.EventTags = new List<string>();
		for (int i = 0; i < EventTagsLength; i++)
		{
			_o.EventTags.Add(EventTags(i));
		}
	}

	public static Offset<IClientSendTagEventToControlCharacter> Pack(FlatBufferBuilder builder, IClientSendTagEventToControlCharacterT _o)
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
		VectorOffset eventTagsOffset = default;
		if (_o.EventTags != null)
		{
			StringOffset[] array = new StringOffset[_o.EventTags.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.EventTags[i]);
			}
			eventTagsOffset = CreateEventTagsVector(builder, array);
		}
		return CreateIClientSendTagEventToControlCharacter(builder, _o.Type, eventTagsOffset);
	}
}
