using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IToggleScanSplineEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETraceSplineOptionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETraceSplineOptionType.Open;
			}
			return (ETraceSplineOptionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IToggleScanSplineEffect GetRootAsIToggleScanSplineEffect(ByteBuffer _bb)
	{
		return GetRootAsIToggleScanSplineEffect(_bb, default);
	}

	public static IToggleScanSplineEffect GetRootAsIToggleScanSplineEffect(ByteBuffer _bb, IToggleScanSplineEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IToggleScanSplineEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IToggleScanSplineEffect> CreateIToggleScanSplineEffect(FlatBufferBuilder builder, ETraceSplineOptionType Type = ETraceSplineOptionType.Open)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIToggleScanSplineEffect(builder);
	}

	public static void StartIToggleScanSplineEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETraceSplineOptionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IToggleScanSplineEffect> EndIToggleScanSplineEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IToggleScanSplineEffect>(builder.EndTable());
	}

	public IToggleScanSplineEffectT UnPack()
	{
		IToggleScanSplineEffectT toggleScanSplineEffectT = new IToggleScanSplineEffectT();
		UnPackTo(toggleScanSplineEffectT);
		return toggleScanSplineEffectT;
	}

	public void UnPackTo(IToggleScanSplineEffectT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IToggleScanSplineEffect> Pack(FlatBufferBuilder builder, IToggleScanSplineEffectT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIToggleScanSplineEffect(builder, _o.Type);
	}
}
