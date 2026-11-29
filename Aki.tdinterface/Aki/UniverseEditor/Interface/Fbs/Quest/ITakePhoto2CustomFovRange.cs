using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2CustomFovRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MinFov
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

	public int MaxFov
	{
		get
		{
			int num = __p.__offset(6);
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

	public static ITakePhoto2CustomFovRange GetRootAsITakePhoto2CustomFovRange(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2CustomFovRange(_bb, default);
	}

	public static ITakePhoto2CustomFovRange GetRootAsITakePhoto2CustomFovRange(ByteBuffer _bb, ITakePhoto2CustomFovRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2CustomFovRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITakePhoto2CustomFovRange> CreateITakePhoto2CustomFovRange(FlatBufferBuilder builder, int MinFov = 0, int MaxFov = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMaxFov(builder, MaxFov);
		AddMinFov(builder, MinFov);
		return EndITakePhoto2CustomFovRange(builder);
	}

	public static void StartITakePhoto2CustomFovRange(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMinFov(FlatBufferBuilder builder, int minFov)
	{
		builder.AddInt(0, minFov, 0);
	}

	public static void AddMaxFov(FlatBufferBuilder builder, int maxFov)
	{
		builder.AddInt(1, maxFov, 0);
	}

	public static Offset<ITakePhoto2CustomFovRange> EndITakePhoto2CustomFovRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2CustomFovRange>(builder.EndTable());
	}

	public ITakePhoto2CustomFovRangeT UnPack()
	{
		ITakePhoto2CustomFovRangeT takePhoto2CustomFovRangeT = new ITakePhoto2CustomFovRangeT();
		UnPackTo(takePhoto2CustomFovRangeT);
		return takePhoto2CustomFovRangeT;
	}

	public void UnPackTo(ITakePhoto2CustomFovRangeT _o)
	{
		_o.MinFov = MinFov;
		_o.MaxFov = MaxFov;
	}

	public static Offset<ITakePhoto2CustomFovRange> Pack(FlatBufferBuilder builder, ITakePhoto2CustomFovRangeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITakePhoto2CustomFovRange(builder, _o.MinFov, _o.MaxFov);
	}
}
