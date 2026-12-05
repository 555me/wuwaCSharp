using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IEntityRefSearchProp : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string SearchText
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ResultCount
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

	public int ResultIndex
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IEntityRefSearchProp GetRootAsIEntityRefSearchProp(ByteBuffer _bb)
	{
		return GetRootAsIEntityRefSearchProp(_bb, default);
	}

	public static IEntityRefSearchProp GetRootAsIEntityRefSearchProp(ByteBuffer _bb, IEntityRefSearchProp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityRefSearchProp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSearchTextBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetSearchTextArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IEntityRefSearchProp> CreateIEntityRefSearchProp(FlatBufferBuilder builder, StringOffset SearchTextOffset = default(StringOffset), int ResultCount = 0, int ResultIndex = 0, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddResultIndex(builder, ResultIndex);
		AddResultCount(builder, ResultCount);
		AddSearchText(builder, SearchTextOffset);
		AddNullMask(builder, NullMask);
		return EndIEntityRefSearchProp(builder);
	}

	public static void StartIEntityRefSearchProp(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddSearchText(FlatBufferBuilder builder, StringOffset searchTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, searchTextOffset.Value, 0);
	}

	public static void AddResultCount(FlatBufferBuilder builder, int resultCount)
	{
		builder.AddInt(1, resultCount, 0);
	}

	public static void AddResultIndex(FlatBufferBuilder builder, int resultIndex)
	{
		builder.AddInt(2, resultIndex, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IEntityRefSearchProp> EndIEntityRefSearchProp(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityRefSearchProp>(builder.EndTable());
	}

	public IEntityRefSearchPropT UnPack()
	{
		IEntityRefSearchPropT entityRefSearchPropT = new IEntityRefSearchPropT();
		UnPackTo(entityRefSearchPropT);
		return entityRefSearchPropT;
	}

	public void UnPackTo(IEntityRefSearchPropT _o)
	{
		_o.SearchText = SearchText;
		_o.ResultCount = ResultCount;
		_o.ResultIndex = ResultIndex;
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityRefSearchProp> Pack(FlatBufferBuilder builder, IEntityRefSearchPropT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset searchTextOffset = ((_o.SearchText == null) ? default(StringOffset) : builder.CreateString(_o.SearchText));
		return CreateIEntityRefSearchProp(builder, searchTextOffset, _o.ResultCount, _o.ResultIndex, _o.NullMask);
	}
}
