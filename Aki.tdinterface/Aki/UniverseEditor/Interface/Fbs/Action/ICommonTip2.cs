using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICommonTip2 : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ICommonTip2PrepareCountdown? TipOption
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ICommonTip2PrepareCountdown).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICommonTip2 GetRootAsICommonTip2(ByteBuffer _bb)
	{
		return GetRootAsICommonTip2(_bb, default);
	}

	public static ICommonTip2 GetRootAsICommonTip2(ByteBuffer _bb, ICommonTip2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonTip2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICommonTip2> CreateICommonTip2(FlatBufferBuilder builder, Offset<ICommonTip2PrepareCountdown> TipOptionOffset = default(Offset<ICommonTip2PrepareCountdown>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddTipOption(builder, TipOptionOffset);
		return EndICommonTip2(builder);
	}

	public static void StartICommonTip2(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddTipOption(FlatBufferBuilder builder, Offset<ICommonTip2PrepareCountdown> tipOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tipOptionOffset.Value, 0);
	}

	public static Offset<ICommonTip2> EndICommonTip2(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonTip2>(builder.EndTable());
	}

	public ICommonTip2T UnPack()
	{
		ICommonTip2T commonTip2T = new ICommonTip2T();
		UnPackTo(commonTip2T);
		return commonTip2T;
	}

	public void UnPackTo(ICommonTip2T _o)
	{
		_o.TipOption = (TipOption.HasValue ? TipOption.Value.UnPack() : null);
	}

	public static Offset<ICommonTip2> Pack(FlatBufferBuilder builder, ICommonTip2T _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICommonTip2PrepareCountdown> tipOptionOffset = ((_o.TipOption == null) ? default(Offset<ICommonTip2PrepareCountdown>) : ICommonTip2PrepareCountdown.Pack(builder, _o.TipOption));
		return CreateICommonTip2(builder, tipOptionOffset);
	}
}
