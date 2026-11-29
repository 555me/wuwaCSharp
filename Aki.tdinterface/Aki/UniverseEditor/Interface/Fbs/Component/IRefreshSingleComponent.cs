using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRefreshSingleComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int RefreshInterval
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

	public string TemplateGuid
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IRefreshSingleComponent GetRootAsIRefreshSingleComponent(ByteBuffer _bb)
	{
		return GetRootAsIRefreshSingleComponent(_bb, default);
	}

	public static IRefreshSingleComponent GetRootAsIRefreshSingleComponent(ByteBuffer _bb, IRefreshSingleComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRefreshSingleComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTemplateGuidBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTemplateGuidArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IRefreshSingleComponent> CreateIRefreshSingleComponent(FlatBufferBuilder builder, bool Disabled = false, int RefreshInterval = 0, bool DelayRefresh = false, StringOffset TemplateGuidOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTemplateGuid(builder, TemplateGuidOffset);
		AddRefreshInterval(builder, RefreshInterval);
		AddNullMask(builder, NullMask);
		AddDelayRefresh(builder, DelayRefresh);
		AddDisabled(builder, Disabled);
		return EndIRefreshSingleComponent(builder);
	}

	public static void StartIRefreshSingleComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddRefreshInterval(FlatBufferBuilder builder, int refreshInterval)
	{
		builder.AddInt(1, refreshInterval, 0);
	}

	public static void AddDelayRefresh(FlatBufferBuilder builder, bool delayRefresh)
	{
		builder.AddBool(2, delayRefresh, false);
	}

	public static void AddTemplateGuid(FlatBufferBuilder builder, StringOffset templateGuidOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, templateGuidOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IRefreshSingleComponent> EndIRefreshSingleComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRefreshSingleComponent>(builder.EndTable());
	}

	public IRefreshSingleComponentT UnPack()
	{
		IRefreshSingleComponentT refreshSingleComponentT = new IRefreshSingleComponentT();
		UnPackTo(refreshSingleComponentT);
		return refreshSingleComponentT;
	}

	public void UnPackTo(IRefreshSingleComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.RefreshInterval = RefreshInterval;
		_o.DelayRefresh = DelayRefresh;
		_o.TemplateGuid = TemplateGuid;
		_o.NullMask = NullMask;
	}

	public static Offset<IRefreshSingleComponent> Pack(FlatBufferBuilder builder, IRefreshSingleComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset templateGuidOffset = ((_o.TemplateGuid == null) ? default(StringOffset) : builder.CreateString(_o.TemplateGuid));
		return CreateIRefreshSingleComponent(builder, _o.Disabled, _o.RefreshInterval, _o.DelayRefresh, templateGuidOffset, _o.NullMask);
	}
}
