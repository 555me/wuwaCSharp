using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITransitionPopupLeftBottomTransition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETransitionPopupStyleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETransitionPopupStyleType.LeftTopTip;
			}
			return (ETransitionPopupStyleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TitleText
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

	public string ContentText
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ITransitionPopupLeftBottomTransition GetRootAsITransitionPopupLeftBottomTransition(ByteBuffer _bb)
	{
		return GetRootAsITransitionPopupLeftBottomTransition(_bb, default);
	}

	public static ITransitionPopupLeftBottomTransition GetRootAsITransitionPopupLeftBottomTransition(ByteBuffer _bb, ITransitionPopupLeftBottomTransition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITransitionPopupLeftBottomTransition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTitleTextBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTitleTextArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetContentTextBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetContentTextArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ITransitionPopupLeftBottomTransition> CreateITransitionPopupLeftBottomTransition(FlatBufferBuilder builder, ETransitionPopupStyleType Type = ETransitionPopupStyleType.LeftTopTip, StringOffset TitleTextOffset = default(StringOffset), StringOffset ContentTextOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddContentText(builder, ContentTextOffset);
		AddTitleText(builder, TitleTextOffset);
		AddType(builder, Type);
		return EndITransitionPopupLeftBottomTransition(builder);
	}

	public static void StartITransitionPopupLeftBottomTransition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETransitionPopupStyleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTitleText(FlatBufferBuilder builder, StringOffset titleTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, titleTextOffset.Value, 0);
	}

	public static void AddContentText(FlatBufferBuilder builder, StringOffset contentTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, contentTextOffset.Value, 0);
	}

	public static Offset<ITransitionPopupLeftBottomTransition> EndITransitionPopupLeftBottomTransition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITransitionPopupLeftBottomTransition>(builder.EndTable());
	}

	public ITransitionPopupLeftBottomTransitionT UnPack()
	{
		ITransitionPopupLeftBottomTransitionT transitionPopupLeftBottomTransitionT = new ITransitionPopupLeftBottomTransitionT();
		UnPackTo(transitionPopupLeftBottomTransitionT);
		return transitionPopupLeftBottomTransitionT;
	}

	public void UnPackTo(ITransitionPopupLeftBottomTransitionT _o)
	{
		_o.Type = Type;
		_o.TitleText = TitleText;
		_o.ContentText = ContentText;
	}

	public static Offset<ITransitionPopupLeftBottomTransition> Pack(FlatBufferBuilder builder, ITransitionPopupLeftBottomTransitionT _o)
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
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset titleTextOffset = ((_o.TitleText == null) ? default(StringOffset) : builder.CreateString(_o.TitleText));
		StringOffset contentTextOffset = ((_o.ContentText == null) ? default(StringOffset) : builder.CreateString(_o.ContentText));
		return CreateITransitionPopupLeftBottomTransition(builder, _o.Type, titleTextOffset, contentTextOffset);
	}
}
