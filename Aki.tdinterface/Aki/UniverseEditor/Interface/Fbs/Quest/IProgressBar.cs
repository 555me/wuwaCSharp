using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IProgressBar : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EProgressBarStyle ProgressStyle
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EProgressBarStyle.Default;
			}
			return (EProgressBarStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IProgressCalculate? ProgressCalculate
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IProgressCalculate).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IProgressBar GetRootAsIProgressBar(ByteBuffer _bb)
	{
		return GetRootAsIProgressBar(_bb, default);
	}

	public static IProgressBar GetRootAsIProgressBar(ByteBuffer _bb, IProgressBar obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProgressBar __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IProgressBar> CreateIProgressBar(FlatBufferBuilder builder, EProgressBarStyle ProgressStyle = EProgressBarStyle.Default, Offset<IProgressCalculate> ProgressCalculateOffset = default(Offset<IProgressCalculate>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddProgressCalculate(builder, ProgressCalculateOffset);
		AddProgressStyle(builder, ProgressStyle);
		return EndIProgressBar(builder);
	}

	public static void StartIProgressBar(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddProgressStyle(FlatBufferBuilder builder, EProgressBarStyle progressStyle)
	{
		builder.AddByte(0, (byte)progressStyle, (byte)0);
	}

	public static void AddProgressCalculate(FlatBufferBuilder builder, Offset<IProgressCalculate> progressCalculateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, progressCalculateOffset.Value, 0);
	}

	public static Offset<IProgressBar> EndIProgressBar(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IProgressBar>(builder.EndTable());
	}

	public IProgressBarT UnPack()
	{
		IProgressBarT progressBarT = new IProgressBarT();
		UnPackTo(progressBarT);
		return progressBarT;
	}

	public void UnPackTo(IProgressBarT _o)
	{
		_o.ProgressStyle = ProgressStyle;
		_o.ProgressCalculate = (ProgressCalculate.HasValue ? ProgressCalculate.Value.UnPack() : null);
	}

	public static Offset<IProgressBar> Pack(FlatBufferBuilder builder, IProgressBarT _o)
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
		Offset<IProgressCalculate> progressCalculateOffset = ((_o.ProgressCalculate == null) ? default(Offset<IProgressCalculate>) : IProgressCalculate.Pack(builder, _o.ProgressCalculate));
		return CreateIProgressBar(builder, _o.ProgressStyle, progressCalculateOffset);
	}
}
