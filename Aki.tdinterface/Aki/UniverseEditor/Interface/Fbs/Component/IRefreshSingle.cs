using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRefreshSingle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RefreshInterval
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

	public int MaxRefreshTimes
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

	public bool DelayRefresh
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ITempleGuid? TemplateGuid
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ITempleGuid).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRefreshSingle GetRootAsIRefreshSingle(ByteBuffer _bb)
	{
		return GetRootAsIRefreshSingle(_bb, default);
	}

	public static IRefreshSingle GetRootAsIRefreshSingle(ByteBuffer _bb, IRefreshSingle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRefreshSingle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRefreshSingle> CreateIRefreshSingle(FlatBufferBuilder builder, int RefreshInterval = 0, int MaxRefreshTimes = 0, bool DelayRefresh = false, Offset<ITempleGuid> TemplateGuidOffset = default(Offset<ITempleGuid>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTemplateGuid(builder, TemplateGuidOffset);
		AddMaxRefreshTimes(builder, MaxRefreshTimes);
		AddRefreshInterval(builder, RefreshInterval);
		AddDelayRefresh(builder, DelayRefresh);
		return EndIRefreshSingle(builder);
	}

	public static void StartIRefreshSingle(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddRefreshInterval(FlatBufferBuilder builder, int refreshInterval)
	{
		builder.AddInt(0, refreshInterval, 0);
	}

	public static void AddMaxRefreshTimes(FlatBufferBuilder builder, int maxRefreshTimes)
	{
		builder.AddInt(1, maxRefreshTimes, 0);
	}

	public static void AddDelayRefresh(FlatBufferBuilder builder, bool delayRefresh)
	{
		builder.AddBool(2, delayRefresh, false);
	}

	public static void AddTemplateGuid(FlatBufferBuilder builder, Offset<ITempleGuid> templateGuidOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, templateGuidOffset.Value, 0);
	}

	public static Offset<IRefreshSingle> EndIRefreshSingle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRefreshSingle>(builder.EndTable());
	}

	public IRefreshSingleT UnPack()
	{
		IRefreshSingleT refreshSingleT = new IRefreshSingleT();
		UnPackTo(refreshSingleT);
		return refreshSingleT;
	}

	public void UnPackTo(IRefreshSingleT _o)
	{
		_o.RefreshInterval = RefreshInterval;
		_o.MaxRefreshTimes = MaxRefreshTimes;
		_o.DelayRefresh = DelayRefresh;
		_o.TemplateGuid = (TemplateGuid.HasValue ? TemplateGuid.Value.UnPack() : null);
	}

	public static Offset<IRefreshSingle> Pack(FlatBufferBuilder builder, IRefreshSingleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITempleGuid> templateGuidOffset = ((_o.TemplateGuid == null) ? default(Offset<ITempleGuid>) : ITempleGuid.Pack(builder, _o.TemplateGuid));
		return CreateIRefreshSingle(builder, _o.RefreshInterval, _o.MaxRefreshTimes, _o.DelayRefresh, templateGuidOffset);
	}
}
