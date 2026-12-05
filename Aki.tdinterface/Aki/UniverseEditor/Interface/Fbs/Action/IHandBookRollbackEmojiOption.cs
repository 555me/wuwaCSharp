using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHandBookRollbackEmojiOption : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHandBookProgressType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHandBookProgressType.GrantEmoji;
			}
			return (EHandBookProgressType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EmojiIdsLength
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

	public static IHandBookRollbackEmojiOption GetRootAsIHandBookRollbackEmojiOption(ByteBuffer _bb)
	{
		return GetRootAsIHandBookRollbackEmojiOption(_bb, default);
	}

	public static IHandBookRollbackEmojiOption GetRootAsIHandBookRollbackEmojiOption(ByteBuffer _bb, IHandBookRollbackEmojiOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHandBookRollbackEmojiOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int EmojiIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEmojiIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetEmojiIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IHandBookRollbackEmojiOption> CreateIHandBookRollbackEmojiOption(FlatBufferBuilder builder, EHandBookProgressType Type = EHandBookProgressType.GrantEmoji, VectorOffset EmojiIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEmojiIds(builder, EmojiIdsOffset);
		AddType(builder, Type);
		return EndIHandBookRollbackEmojiOption(builder);
	}

	public static void StartIHandBookRollbackEmojiOption(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EHandBookProgressType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEmojiIds(FlatBufferBuilder builder, VectorOffset emojiIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, emojiIdsOffset.Value, 0);
	}

	public static VectorOffset CreateEmojiIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEmojiIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEmojiIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEmojiIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEmojiIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IHandBookRollbackEmojiOption> EndIHandBookRollbackEmojiOption(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHandBookRollbackEmojiOption>(builder.EndTable());
	}

	public IHandBookRollbackEmojiOptionT UnPack()
	{
		IHandBookRollbackEmojiOptionT handBookRollbackEmojiOptionT = new IHandBookRollbackEmojiOptionT();
		UnPackTo(handBookRollbackEmojiOptionT);
		return handBookRollbackEmojiOptionT;
	}

	public void UnPackTo(IHandBookRollbackEmojiOptionT _o)
	{
		_o.Type = Type;
		_o.EmojiIds = new List<int>();
		for (int i = 0; i < EmojiIdsLength; i++)
		{
			_o.EmojiIds.Add(EmojiIds(i));
		}
	}

	public static Offset<IHandBookRollbackEmojiOption> Pack(FlatBufferBuilder builder, IHandBookRollbackEmojiOptionT _o)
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
		VectorOffset emojiIdsOffset = default;
		if (_o.EmojiIds != null)
		{
			int[] data = _o.EmojiIds.ToArray();
			emojiIdsOffset = CreateEmojiIdsVector(builder, data);
		}
		return CreateIHandBookRollbackEmojiOption(builder, _o.Type, emojiIdsOffset);
	}
}
