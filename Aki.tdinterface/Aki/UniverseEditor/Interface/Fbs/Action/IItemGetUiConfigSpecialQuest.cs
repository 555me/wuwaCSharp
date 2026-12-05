using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IItemGetUiConfigSpecialQuest : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EItemGetUiType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EItemGetUiType.None;
			}
			return (EItemGetUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Title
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

	public bool ShowDetail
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

	public static IItemGetUiConfigSpecialQuest GetRootAsIItemGetUiConfigSpecialQuest(ByteBuffer _bb)
	{
		return GetRootAsIItemGetUiConfigSpecialQuest(_bb, default);
	}

	public static IItemGetUiConfigSpecialQuest GetRootAsIItemGetUiConfigSpecialQuest(ByteBuffer _bb, IItemGetUiConfigSpecialQuest obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IItemGetUiConfigSpecialQuest __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTitleBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTitleArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IItemGetUiConfigSpecialQuest> CreateIItemGetUiConfigSpecialQuest(FlatBufferBuilder builder, EItemGetUiType Type = EItemGetUiType.None, StringOffset TitleOffset = default(StringOffset), bool ShowDetail = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTitle(builder, TitleOffset);
		AddNullMask(builder, NullMask);
		AddShowDetail(builder, ShowDetail);
		AddType(builder, Type);
		return EndIItemGetUiConfigSpecialQuest(builder);
	}

	public static void StartIItemGetUiConfigSpecialQuest(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EItemGetUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTitle(FlatBufferBuilder builder, StringOffset titleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, titleOffset.Value, 0);
	}

	public static void AddShowDetail(FlatBufferBuilder builder, bool showDetail)
	{
		builder.AddBool(2, showDetail, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IItemGetUiConfigSpecialQuest> EndIItemGetUiConfigSpecialQuest(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IItemGetUiConfigSpecialQuest>(builder.EndTable());
	}

	public IItemGetUiConfigSpecialQuestT UnPack()
	{
		IItemGetUiConfigSpecialQuestT itemGetUiConfigSpecialQuestT = new IItemGetUiConfigSpecialQuestT();
		UnPackTo(itemGetUiConfigSpecialQuestT);
		return itemGetUiConfigSpecialQuestT;
	}

	public void UnPackTo(IItemGetUiConfigSpecialQuestT _o)
	{
		_o.Type = Type;
		_o.Title = Title;
		_o.ShowDetail = ShowDetail;
		_o.NullMask = NullMask;
	}

	public static Offset<IItemGetUiConfigSpecialQuest> Pack(FlatBufferBuilder builder, IItemGetUiConfigSpecialQuestT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset titleOffset = ((_o.Title == null) ? default(StringOffset) : builder.CreateString(_o.Title));
		return CreateIItemGetUiConfigSpecialQuest(builder, _o.Type, titleOffset, _o.ShowDetail, _o.NullMask);
	}
}
