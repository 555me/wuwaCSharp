using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAfterTeleportConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? Direction
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int BuffEffectIdsLength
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

	public IVectorInfo? TeleportToSelfPos
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int RailEntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string SlidePerformDaPath
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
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

	public static IAfterTeleportConfig GetRootAsIAfterTeleportConfig(ByteBuffer _bb)
	{
		return GetRootAsIAfterTeleportConfig(_bb, default);
	}

	public static IAfterTeleportConfig GetRootAsIAfterTeleportConfig(ByteBuffer _bb, IAfterTeleportConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAfterTeleportConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int BuffEffectIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBuffEffectIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetBuffEffectIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public Span<byte> GetSlidePerformDaPathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetSlidePerformDaPathArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IAfterTeleportConfig> CreateIAfterTeleportConfig(FlatBufferBuilder builder, Offset<IVectorInfo> DirectionOffset = default(Offset<IVectorInfo>), VectorOffset BuffEffectIdsOffset = default(VectorOffset), Offset<IVectorInfo> TeleportToSelfPosOffset = default(Offset<IVectorInfo>), int RailEntityId = 0, StringOffset SlidePerformDaPathOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddSlidePerformDaPath(builder, SlidePerformDaPathOffset);
		AddRailEntityId(builder, RailEntityId);
		AddTeleportToSelfPos(builder, TeleportToSelfPosOffset);
		AddBuffEffectIds(builder, BuffEffectIdsOffset);
		AddDirection(builder, DirectionOffset);
		AddNullMask(builder, NullMask);
		return EndIAfterTeleportConfig(builder);
	}

	public static void StartIAfterTeleportConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDirection(FlatBufferBuilder builder, Offset<IVectorInfo> directionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, directionOffset.Value, 0);
	}

	public static void AddBuffEffectIds(FlatBufferBuilder builder, VectorOffset buffEffectIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, buffEffectIdsOffset.Value, 0);
	}

	public static VectorOffset CreateBuffEffectIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffEffectIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffEffectIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffEffectIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBuffEffectIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTeleportToSelfPos(FlatBufferBuilder builder, Offset<IVectorInfo> teleportToSelfPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, teleportToSelfPosOffset.Value, 0);
	}

	public static void AddRailEntityId(FlatBufferBuilder builder, int railEntityId)
	{
		builder.AddInt(3, railEntityId, 0);
	}

	public static void AddSlidePerformDaPath(FlatBufferBuilder builder, StringOffset slidePerformDaPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, slidePerformDaPathOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IAfterTeleportConfig> EndIAfterTeleportConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAfterTeleportConfig>(builder.EndTable());
	}

	public IAfterTeleportConfigT UnPack()
	{
		IAfterTeleportConfigT afterTeleportConfigT = new IAfterTeleportConfigT();
		UnPackTo(afterTeleportConfigT);
		return afterTeleportConfigT;
	}

	public void UnPackTo(IAfterTeleportConfigT _o)
	{
		_o.Direction = (Direction.HasValue ? Direction.Value.UnPack() : null);
		_o.BuffEffectIds = new List<int>();
		for (int i = 0; i < BuffEffectIdsLength; i++)
		{
			_o.BuffEffectIds.Add(BuffEffectIds(i));
		}
		_o.TeleportToSelfPos = (TeleportToSelfPos.HasValue ? TeleportToSelfPos.Value.UnPack() : null);
		_o.RailEntityId = RailEntityId;
		_o.SlidePerformDaPath = SlidePerformDaPath;
		_o.NullMask = NullMask;
	}

	public static Offset<IAfterTeleportConfig> Pack(FlatBufferBuilder builder, IAfterTeleportConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> directionOffset = ((_o.Direction == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Direction));
		VectorOffset buffEffectIdsOffset = default;
		if (_o.BuffEffectIds != null)
		{
			int[] data = _o.BuffEffectIds.ToArray();
			buffEffectIdsOffset = CreateBuffEffectIdsVector(builder, data);
		}
		Offset<IVectorInfo> teleportToSelfPosOffset = ((_o.TeleportToSelfPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.TeleportToSelfPos));
		StringOffset slidePerformDaPathOffset = ((_o.SlidePerformDaPath == null) ? default(StringOffset) : builder.CreateString(_o.SlidePerformDaPath));
		return CreateIAfterTeleportConfig(builder, directionOffset, buffEffectIdsOffset, teleportToSelfPosOffset, _o.RailEntityId, slidePerformDaPathOffset, _o.NullMask);
	}
}
