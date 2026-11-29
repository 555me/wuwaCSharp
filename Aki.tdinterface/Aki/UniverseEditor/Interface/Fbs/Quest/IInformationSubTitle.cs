using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IInformationSubTitle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TidTitle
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

	public string TidContent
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInformationSubTitle GetRootAsIInformationSubTitle(ByteBuffer _bb)
	{
		return GetRootAsIInformationSubTitle(_bb, default);
	}

	public static IInformationSubTitle GetRootAsIInformationSubTitle(ByteBuffer _bb, IInformationSubTitle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInformationSubTitle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidTitleBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTidTitleArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetTidContentBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidContentArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IInformationSubTitle> CreateIInformationSubTitle(FlatBufferBuilder builder, StringOffset TidTitleOffset = default(StringOffset), StringOffset TidContentOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTidContent(builder, TidContentOffset);
		AddTidTitle(builder, TidTitleOffset);
		return EndIInformationSubTitle(builder);
	}

	public static void StartIInformationSubTitle(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTidTitle(FlatBufferBuilder builder, StringOffset tidTitleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tidTitleOffset.Value, 0);
	}

	public static void AddTidContent(FlatBufferBuilder builder, StringOffset tidContentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidContentOffset.Value, 0);
	}

	public static Offset<IInformationSubTitle> EndIInformationSubTitle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInformationSubTitle>(builder.EndTable());
	}

	public IInformationSubTitleT UnPack()
	{
		IInformationSubTitleT informationSubTitleT = new IInformationSubTitleT();
		UnPackTo(informationSubTitleT);
		return informationSubTitleT;
	}

	public void UnPackTo(IInformationSubTitleT _o)
	{
		_o.TidTitle = TidTitle;
		_o.TidContent = TidContent;
	}

	public static Offset<IInformationSubTitle> Pack(FlatBufferBuilder builder, IInformationSubTitleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidTitleOffset = ((_o.TidTitle == null) ? default(StringOffset) : builder.CreateString(_o.TidTitle));
		StringOffset tidContentOffset = ((_o.TidContent == null) ? default(StringOffset) : builder.CreateString(_o.TidContent));
		return CreateIInformationSubTitle(builder, tidTitleOffset, tidContentOffset);
	}
}
