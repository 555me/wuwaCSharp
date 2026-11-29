using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMovementPlatformConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PlayerAttachTagsLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SafePointId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public static IMovementPlatformConfig GetRootAsIMovementPlatformConfig(ByteBuffer _bb)
	{
		return GetRootAsIMovementPlatformConfig(_bb, default);
	}

	public static IMovementPlatformConfig GetRootAsIMovementPlatformConfig(ByteBuffer _bb, IMovementPlatformConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMovementPlatformConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PlayerAttachTags(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPlayerAttachTagsBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetPlayerAttachTagsArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public static Offset<IMovementPlatformConfig> CreateIMovementPlatformConfig(FlatBufferBuilder builder, VectorOffset PlayerAttachTagsOffset = default(VectorOffset), int SafePointId = 0, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSafePointId(builder, SafePointId);
		AddPlayerAttachTags(builder, PlayerAttachTagsOffset);
		AddNullMask(builder, NullMask);
		return EndIMovementPlatformConfig(builder);
	}

	public static void StartIMovementPlatformConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddPlayerAttachTags(FlatBufferBuilder builder, VectorOffset playerAttachTagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, playerAttachTagsOffset.Value, 0);
	}

	public static VectorOffset CreatePlayerAttachTagsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePlayerAttachTagsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePlayerAttachTagsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePlayerAttachTagsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPlayerAttachTagsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSafePointId(FlatBufferBuilder builder, int safePointId)
	{
		builder.AddInt(1, safePointId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IMovementPlatformConfig> EndIMovementPlatformConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMovementPlatformConfig>(builder.EndTable());
	}

	public IMovementPlatformConfigT UnPack()
	{
		IMovementPlatformConfigT movementPlatformConfigT = new IMovementPlatformConfigT();
		UnPackTo(movementPlatformConfigT);
		return movementPlatformConfigT;
	}

	public void UnPackTo(IMovementPlatformConfigT _o)
	{
		_o.PlayerAttachTags = new List<int>();
		for (int i = 0; i < PlayerAttachTagsLength; i++)
		{
			_o.PlayerAttachTags.Add(PlayerAttachTags(i));
		}
		_o.SafePointId = SafePointId;
		_o.NullMask = NullMask;
	}

	public static Offset<IMovementPlatformConfig> Pack(FlatBufferBuilder builder, IMovementPlatformConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset playerAttachTagsOffset = default;
		if (_o.PlayerAttachTags != null)
		{
			int[] data = _o.PlayerAttachTags.ToArray();
			playerAttachTagsOffset = CreatePlayerAttachTagsVector(builder, data);
		}
		return CreateIMovementPlatformConfig(builder, playerAttachTagsOffset, _o.SafePointId, _o.NullMask);
	}
}
