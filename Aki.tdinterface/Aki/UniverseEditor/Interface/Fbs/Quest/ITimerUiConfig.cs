using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITimerUiConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETimerUiType UiType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETimerUiType.Default;
			}
			return (ETimerUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TidTitle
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

	public static ITimerUiConfig GetRootAsITimerUiConfig(ByteBuffer _bb)
	{
		return GetRootAsITimerUiConfig(_bb, default);
	}

	public static ITimerUiConfig GetRootAsITimerUiConfig(ByteBuffer _bb, ITimerUiConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimerUiConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidTitleBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidTitleArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ITimerUiConfig> CreateITimerUiConfig(FlatBufferBuilder builder, ETimerUiType UiType = ETimerUiType.Default, StringOffset TidTitleOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTidTitle(builder, TidTitleOffset);
		AddUiType(builder, UiType);
		return EndITimerUiConfig(builder);
	}

	public static void StartITimerUiConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddUiType(FlatBufferBuilder builder, ETimerUiType uiType)
	{
		builder.AddByte(0, (byte)uiType, (byte)0);
	}

	public static void AddTidTitle(FlatBufferBuilder builder, StringOffset tidTitleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidTitleOffset.Value, 0);
	}

	public static Offset<ITimerUiConfig> EndITimerUiConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimerUiConfig>(builder.EndTable());
	}

	public ITimerUiConfigT UnPack()
	{
		ITimerUiConfigT timerUiConfigT = new ITimerUiConfigT();
		UnPackTo(timerUiConfigT);
		return timerUiConfigT;
	}

	public void UnPackTo(ITimerUiConfigT _o)
	{
		_o.UiType = UiType;
		_o.TidTitle = TidTitle;
	}

	public static Offset<ITimerUiConfig> Pack(FlatBufferBuilder builder, ITimerUiConfigT _o)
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
		StringOffset tidTitleOffset = ((_o.TidTitle == null) ? default(StringOffset) : builder.CreateString(_o.TidTitle));
		return CreateITimerUiConfig(builder, _o.UiType, tidTitleOffset);
	}
}
