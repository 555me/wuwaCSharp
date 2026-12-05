using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICommonTipFirstComplete : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonTipType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return (ECommonTipType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TidText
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

	public static ICommonTipFirstComplete GetRootAsICommonTipFirstComplete(ByteBuffer _bb)
	{
		return GetRootAsICommonTipFirstComplete(_bb, default);
	}

	public static ICommonTipFirstComplete GetRootAsICommonTipFirstComplete(ByteBuffer _bb, ICommonTipFirstComplete obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonTipFirstComplete __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidTextBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidTextArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ICommonTipFirstComplete> CreateICommonTipFirstComplete(FlatBufferBuilder builder, ECommonTipType Type = ECommonTipType.ChallengeCondition, StringOffset TidTextOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTidText(builder, TidTextOffset);
		AddType(builder, Type);
		return EndICommonTipFirstComplete(builder);
	}

	public static void StartICommonTipFirstComplete(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTipType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTidText(FlatBufferBuilder builder, StringOffset tidTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidTextOffset.Value, 0);
	}

	public static Offset<ICommonTipFirstComplete> EndICommonTipFirstComplete(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonTipFirstComplete>(builder.EndTable());
	}

	public ICommonTipFirstCompleteT UnPack()
	{
		ICommonTipFirstCompleteT commonTipFirstCompleteT = new ICommonTipFirstCompleteT();
		UnPackTo(commonTipFirstCompleteT);
		return commonTipFirstCompleteT;
	}

	public void UnPackTo(ICommonTipFirstCompleteT _o)
	{
		_o.Type = Type;
		_o.TidText = TidText;
	}

	public static Offset<ICommonTipFirstComplete> Pack(FlatBufferBuilder builder, ICommonTipFirstCompleteT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidTextOffset = ((_o.TidText == null) ? default(StringOffset) : builder.CreateString(_o.TidText));
		return CreateICommonTipFirstComplete(builder, _o.Type, tidTextOffset);
	}
}
