using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveInteractScOption : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemOptionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemOptionType.RogueRandomEvent;
			}
			return (ESystemOptionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SystemOptionsLength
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

	public bool KeepPreTalkItem
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ScIdsLength
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ILiveInteractScOption GetRootAsILiveInteractScOption(ByteBuffer _bb)
	{
		return GetRootAsILiveInteractScOption(_bb, default);
	}

	public static ILiveInteractScOption GetRootAsILiveInteractScOption(ByteBuffer _bb, ILiveInteractScOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveInteractScOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISystemOption? SystemOptions(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISystemOption).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int ScIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetScIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetScIdsArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public static Offset<ILiveInteractScOption> CreateILiveInteractScOption(FlatBufferBuilder builder, ESystemOptionType Type = ESystemOptionType.RogueRandomEvent, VectorOffset SystemOptionsOffset = default(VectorOffset), bool KeepPreTalkItem = false, VectorOffset ScIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddScIds(builder, ScIdsOffset);
		AddSystemOptions(builder, SystemOptionsOffset);
		AddNullMask(builder, NullMask);
		AddKeepPreTalkItem(builder, KeepPreTalkItem);
		AddType(builder, Type);
		return EndILiveInteractScOption(builder);
	}

	public static void StartILiveInteractScOption(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemOptionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSystemOptions(FlatBufferBuilder builder, VectorOffset systemOptionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, systemOptionsOffset.Value, 0);
	}

	public static VectorOffset CreateSystemOptionsVector(FlatBufferBuilder builder, Offset<ISystemOption>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSystemOptionsVectorBlock(FlatBufferBuilder builder, Offset<ISystemOption>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISystemOption>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSystemOptionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISystemOption>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISystemOption>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSystemOptionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISystemOption>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSystemOptionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddKeepPreTalkItem(FlatBufferBuilder builder, bool keepPreTalkItem)
	{
		builder.AddBool(2, keepPreTalkItem, false);
	}

	public static void AddScIds(FlatBufferBuilder builder, VectorOffset scIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, scIdsOffset.Value, 0);
	}

	public static VectorOffset CreateScIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateScIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateScIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateScIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartScIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ILiveInteractScOption> EndILiveInteractScOption(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveInteractScOption>(builder.EndTable());
	}

	public ILiveInteractScOptionT UnPack()
	{
		ILiveInteractScOptionT liveInteractScOptionT = new ILiveInteractScOptionT();
		UnPackTo(liveInteractScOptionT);
		return liveInteractScOptionT;
	}

	public void UnPackTo(ILiveInteractScOptionT _o)
	{
		_o.Type = Type;
		_o.SystemOptions = new List<ISystemOptionT>();
		for (int i = 0; i < SystemOptionsLength; i++)
		{
			_o.SystemOptions.Add(SystemOptions(i).HasValue ? SystemOptions(i).Value.UnPack() : null);
		}
		_o.KeepPreTalkItem = KeepPreTalkItem;
		_o.ScIds = new List<int>();
		for (int j = 0; j < ScIdsLength; j++)
		{
			_o.ScIds.Add(ScIds(j));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ILiveInteractScOption> Pack(FlatBufferBuilder builder, ILiveInteractScOptionT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset systemOptionsOffset = default;
		if (_o.SystemOptions != null)
		{
			Offset<ISystemOption>[] array = new Offset<ISystemOption>[_o.SystemOptions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISystemOption.Pack(builder, _o.SystemOptions[i]);
			}
			systemOptionsOffset = CreateSystemOptionsVector(builder, array);
		}
		VectorOffset scIdsOffset = default;
		if (_o.ScIds != null)
		{
			int[] data = _o.ScIds.ToArray();
			scIdsOffset = CreateScIdsVector(builder, data);
		}
		return CreateILiveInteractScOption(builder, _o.Type, systemOptionsOffset, _o.KeepPreTalkItem, scIdsOffset, _o.NullMask);
	}
}
