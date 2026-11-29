using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkEffectStop : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkEffectActionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkEffectActionType.Play;
			}
			return (ETalkEffectActionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EffectKeysLength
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

	public float DelayTime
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

	public bool ImmediatelyDestroy
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static ITalkEffectStop GetRootAsITalkEffectStop(ByteBuffer _bb)
	{
		return GetRootAsITalkEffectStop(_bb, default);
	}

	public static ITalkEffectStop GetRootAsITalkEffectStop(ByteBuffer _bb, ITalkEffectStop obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkEffectStop __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string EffectKeys(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<ITalkEffectStop> CreateITalkEffectStop(FlatBufferBuilder builder, ETalkEffectActionType Type = ETalkEffectActionType.Play, VectorOffset EffectKeysOffset = default(VectorOffset), float DelayTime = 0f, bool ImmediatelyDestroy = false, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddDelayTime(builder, DelayTime);
		AddEffectKeys(builder, EffectKeysOffset);
		AddNullMask(builder, NullMask);
		AddImmediatelyDestroy(builder, ImmediatelyDestroy);
		AddType(builder, Type);
		return EndITalkEffectStop(builder);
	}

	public static void StartITalkEffectStop(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkEffectActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEffectKeys(FlatBufferBuilder builder, VectorOffset effectKeysOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectKeysOffset.Value, 0);
	}

	public static VectorOffset CreateEffectKeysVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectKeysVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectKeysVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectKeysVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEffectKeysVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(2, delayTime, 0.0);
	}

	public static void AddImmediatelyDestroy(FlatBufferBuilder builder, bool immediatelyDestroy)
	{
		builder.AddBool(3, immediatelyDestroy, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ITalkEffectStop> EndITalkEffectStop(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkEffectStop>(builder.EndTable());
	}

	public ITalkEffectStopT UnPack()
	{
		ITalkEffectStopT talkEffectStopT = new ITalkEffectStopT();
		UnPackTo(talkEffectStopT);
		return talkEffectStopT;
	}

	public void UnPackTo(ITalkEffectStopT _o)
	{
		_o.Type = Type;
		_o.EffectKeys = new List<string>();
		for (int i = 0; i < EffectKeysLength; i++)
		{
			_o.EffectKeys.Add(EffectKeys(i));
		}
		_o.DelayTime = DelayTime;
		_o.ImmediatelyDestroy = ImmediatelyDestroy;
		_o.NullMask = NullMask;
	}

	public static Offset<ITalkEffectStop> Pack(FlatBufferBuilder builder, ITalkEffectStopT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset effectKeysOffset = default;
		if (_o.EffectKeys != null)
		{
			StringOffset[] array = new StringOffset[_o.EffectKeys.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.EffectKeys[i]);
			}
			effectKeysOffset = CreateEffectKeysVector(builder, array);
		}
		return CreateITalkEffectStop(builder, _o.Type, effectKeysOffset, _o.DelayTime, _o.ImmediatelyDestroy, _o.NullMask);
	}
}
