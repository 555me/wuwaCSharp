using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGuideLineCreatorScanOption : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ResponseRange
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGuideLineCreatorScanOption GetRootAsIGuideLineCreatorScanOption(ByteBuffer _bb)
	{
		return GetRootAsIGuideLineCreatorScanOption(_bb, default);
	}

	public static IGuideLineCreatorScanOption GetRootAsIGuideLineCreatorScanOption(ByteBuffer _bb, IGuideLineCreatorScanOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGuideLineCreatorScanOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGuideLineCreatorScanOption> CreateIGuideLineCreatorScanOption(FlatBufferBuilder builder, int ResponseRange = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddResponseRange(builder, ResponseRange);
		return EndIGuideLineCreatorScanOption(builder);
	}

	public static void StartIGuideLineCreatorScanOption(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddResponseRange(FlatBufferBuilder builder, int responseRange)
	{
		builder.AddInt(0, responseRange, 0);
	}

	public static Offset<IGuideLineCreatorScanOption> EndIGuideLineCreatorScanOption(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGuideLineCreatorScanOption>(builder.EndTable());
	}

	public IGuideLineCreatorScanOptionT UnPack()
	{
		IGuideLineCreatorScanOptionT guideLineCreatorScanOptionT = new IGuideLineCreatorScanOptionT();
		UnPackTo(guideLineCreatorScanOptionT);
		return guideLineCreatorScanOptionT;
	}

	public void UnPackTo(IGuideLineCreatorScanOptionT _o)
	{
		_o.ResponseRange = ResponseRange;
	}

	public static Offset<IGuideLineCreatorScanOption> Pack(FlatBufferBuilder builder, IGuideLineCreatorScanOptionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGuideLineCreatorScanOption(builder, _o.ResponseRange);
	}
}
