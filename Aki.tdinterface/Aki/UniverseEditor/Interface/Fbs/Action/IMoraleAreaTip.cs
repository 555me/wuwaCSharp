using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMoraleAreaTip : IFlatbufferObject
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

	public string TidAreaNameText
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

	public string TidRecommendText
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

	public EMoraleAreaType AreaType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EMoraleAreaType.MoraleArea1;
			}
			return (EMoraleAreaType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EMoraleUiType UiType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EMoraleUiType.MoraleUi24;
			}
			return (EMoraleUiType)__p.bb.Get(num + __p.bb_pos);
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

	public static IMoraleAreaTip GetRootAsIMoraleAreaTip(ByteBuffer _bb)
	{
		return GetRootAsIMoraleAreaTip(_bb, default);
	}

	public static IMoraleAreaTip GetRootAsIMoraleAreaTip(ByteBuffer _bb, IMoraleAreaTip obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMoraleAreaTip __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidAreaNameTextBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidAreaNameTextArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetTidRecommendTextBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTidRecommendTextArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IMoraleAreaTip> CreateIMoraleAreaTip(FlatBufferBuilder builder, ECommonTipType Type = ECommonTipType.ChallengeCondition, StringOffset TidAreaNameTextOffset = default(StringOffset), StringOffset TidRecommendTextOffset = default(StringOffset), EMoraleAreaType AreaType = EMoraleAreaType.MoraleArea1, EMoraleUiType UiType = EMoraleUiType.MoraleUi24, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddTidRecommendText(builder, TidRecommendTextOffset);
		AddTidAreaNameText(builder, TidAreaNameTextOffset);
		AddNullMask(builder, NullMask);
		AddUiType(builder, UiType);
		AddAreaType(builder, AreaType);
		AddType(builder, Type);
		return EndIMoraleAreaTip(builder);
	}

	public static void StartIMoraleAreaTip(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTipType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTidAreaNameText(FlatBufferBuilder builder, StringOffset tidAreaNameTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidAreaNameTextOffset.Value, 0);
	}

	public static void AddTidRecommendText(FlatBufferBuilder builder, StringOffset tidRecommendTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, tidRecommendTextOffset.Value, 0);
	}

	public static void AddAreaType(FlatBufferBuilder builder, EMoraleAreaType areaType)
	{
		builder.AddByte(3, (byte)areaType, (byte)0);
	}

	public static void AddUiType(FlatBufferBuilder builder, EMoraleUiType uiType)
	{
		builder.AddByte(4, (byte)uiType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IMoraleAreaTip> EndIMoraleAreaTip(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMoraleAreaTip>(builder.EndTable());
	}

	public IMoraleAreaTipT UnPack()
	{
		IMoraleAreaTipT moraleAreaTipT = new IMoraleAreaTipT();
		UnPackTo(moraleAreaTipT);
		return moraleAreaTipT;
	}

	public void UnPackTo(IMoraleAreaTipT _o)
	{
		_o.Type = Type;
		_o.TidAreaNameText = TidAreaNameText;
		_o.TidRecommendText = TidRecommendText;
		_o.AreaType = AreaType;
		_o.UiType = UiType;
		_o.NullMask = NullMask;
	}

	public static Offset<IMoraleAreaTip> Pack(FlatBufferBuilder builder, IMoraleAreaTipT _o)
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
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidAreaNameTextOffset = ((_o.TidAreaNameText == null) ? default(StringOffset) : builder.CreateString(_o.TidAreaNameText));
		StringOffset tidRecommendTextOffset = ((_o.TidRecommendText == null) ? default(StringOffset) : builder.CreateString(_o.TidRecommendText));
		return CreateIMoraleAreaTip(builder, _o.Type, tidAreaNameTextOffset, tidRecommendTextOffset, _o.AreaType, _o.UiType, _o.NullMask);
	}
}
