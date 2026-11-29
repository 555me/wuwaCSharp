using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportDungeonFunction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnableFunctionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnableFunctionType.TeleportDungeon;
			}
			return (EEnableFunctionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool Enable
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int DungeonListLength
	{
		get
		{
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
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

	public static ITeleportDungeonFunction GetRootAsITeleportDungeonFunction(ByteBuffer _bb)
	{
		return GetRootAsITeleportDungeonFunction(_bb, default);
	}

	public static ITeleportDungeonFunction GetRootAsITeleportDungeonFunction(ByteBuffer _bb, ITeleportDungeonFunction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportDungeonFunction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int DungeonList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDungeonListBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetDungeonListArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public static Offset<ITeleportDungeonFunction> CreateITeleportDungeonFunction(FlatBufferBuilder builder, EEnableFunctionType Type = EEnableFunctionType.TeleportDungeon, bool Enable = false, VectorOffset DungeonListOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddDungeonList(builder, DungeonListOffset);
		AddNullMask(builder, NullMask);
		AddEnable(builder, Enable);
		AddType(builder, Type);
		return EndITeleportDungeonFunction(builder);
	}

	public static void StartITeleportDungeonFunction(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EEnableFunctionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEnable(FlatBufferBuilder builder, bool enable)
	{
		builder.AddBool(1, enable, false);
	}

	public static void AddDungeonList(FlatBufferBuilder builder, VectorOffset dungeonListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, dungeonListOffset.Value, 0);
	}

	public static VectorOffset CreateDungeonListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDungeonListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDungeonListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDungeonListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDungeonListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ITeleportDungeonFunction> EndITeleportDungeonFunction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportDungeonFunction>(builder.EndTable());
	}

	public ITeleportDungeonFunctionT UnPack()
	{
		ITeleportDungeonFunctionT teleportDungeonFunctionT = new ITeleportDungeonFunctionT();
		UnPackTo(teleportDungeonFunctionT);
		return teleportDungeonFunctionT;
	}

	public void UnPackTo(ITeleportDungeonFunctionT _o)
	{
		_o.Type = Type;
		_o.Enable = Enable;
		_o.DungeonList = new List<int>();
		for (int i = 0; i < DungeonListLength; i++)
		{
			_o.DungeonList.Add(DungeonList(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ITeleportDungeonFunction> Pack(FlatBufferBuilder builder, ITeleportDungeonFunctionT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset dungeonListOffset = default;
		if (_o.DungeonList != null)
		{
			int[] data = _o.DungeonList.ToArray();
			dungeonListOffset = CreateDungeonListVector(builder, data);
		}
		return CreateITeleportDungeonFunction(builder, _o.Type, _o.Enable, dungeonListOffset, _o.NullMask);
	}
}
