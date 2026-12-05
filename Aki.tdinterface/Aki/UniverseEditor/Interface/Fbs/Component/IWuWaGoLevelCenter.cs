using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoLevelCenter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWuWaGoEntityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWuWaGoEntityType.LevelCenter;
			}
			return (EWuWaGoEntityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string LevelKey
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int LevelEntityIdsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWuWaGoLevelCenter GetRootAsIWuWaGoLevelCenter(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoLevelCenter(_bb, default);
	}

	public static IWuWaGoLevelCenter GetRootAsIWuWaGoLevelCenter(ByteBuffer _bb, IWuWaGoLevelCenter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoLevelCenter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetLevelKeyBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetLevelKeyArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public int LevelEntityIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLevelEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetLevelEntityIdsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public static Offset<IWuWaGoLevelCenter> CreateIWuWaGoLevelCenter(FlatBufferBuilder builder, EWuWaGoEntityType Type = EWuWaGoEntityType.LevelCenter, StringOffset LevelKeyOffset = default(StringOffset), VectorOffset LevelEntityIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddLevelEntityIds(builder, LevelEntityIdsOffset);
		AddLevelKey(builder, LevelKeyOffset);
		AddType(builder, Type);
		return EndIWuWaGoLevelCenter(builder);
	}

	public static void StartIWuWaGoLevelCenter(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EWuWaGoEntityType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevelKey(FlatBufferBuilder builder, StringOffset levelKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, levelKeyOffset.Value, 0);
	}

	public static void AddLevelEntityIds(FlatBufferBuilder builder, VectorOffset levelEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, levelEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateLevelEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLevelEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IWuWaGoLevelCenter> EndIWuWaGoLevelCenter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWuWaGoLevelCenter>(builder.EndTable());
	}

	public IWuWaGoLevelCenterT UnPack()
	{
		IWuWaGoLevelCenterT wuWaGoLevelCenterT = new IWuWaGoLevelCenterT();
		UnPackTo(wuWaGoLevelCenterT);
		return wuWaGoLevelCenterT;
	}

	public void UnPackTo(IWuWaGoLevelCenterT _o)
	{
		_o.Type = Type;
		_o.LevelKey = LevelKey;
		_o.LevelEntityIds = new List<int>();
		for (int i = 0; i < LevelEntityIdsLength; i++)
		{
			_o.LevelEntityIds.Add(LevelEntityIds(i));
		}
	}

	public static Offset<IWuWaGoLevelCenter> Pack(FlatBufferBuilder builder, IWuWaGoLevelCenterT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset levelKeyOffset = ((_o.LevelKey == null) ? default(StringOffset) : builder.CreateString(_o.LevelKey));
		VectorOffset levelEntityIdsOffset = default;
		if (_o.LevelEntityIds != null)
		{
			int[] data = _o.LevelEntityIds.ToArray();
			levelEntityIdsOffset = CreateLevelEntityIdsVector(builder, data);
		}
		return CreateIWuWaGoLevelCenter(builder, _o.Type, levelKeyOffset, levelEntityIdsOffset);
	}
}
