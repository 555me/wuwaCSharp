using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStealthNearbyTracking : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENearbyTrackingType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENearbyTrackingType.Icon;
			}
			return (ENearbyTrackingType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ShowRange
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

	public int HideRange
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Icon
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

	public IVectorInfo? IconOffset
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStealthNearbyTracking GetRootAsIStealthNearbyTracking(ByteBuffer _bb)
	{
		return GetRootAsIStealthNearbyTracking(_bb, default);
	}

	public static IStealthNearbyTracking GetRootAsIStealthNearbyTracking(ByteBuffer _bb, IStealthNearbyTracking obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStealthNearbyTracking __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IStealthNearbyTracking> CreateIStealthNearbyTracking(FlatBufferBuilder builder, ENearbyTrackingType Type = ENearbyTrackingType.Icon, int ShowRange = 0, int HideRange = 0, StringOffset IconOffset = default(StringOffset), Offset<IVectorInfo> IconOffsetOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddIconOffset(builder, IconOffsetOffset);
		AddIcon(builder, IconOffset);
		AddHideRange(builder, HideRange);
		AddShowRange(builder, ShowRange);
		AddType(builder, Type);
		return EndIStealthNearbyTracking(builder);
	}

	public static void StartIStealthNearbyTracking(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ENearbyTrackingType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddShowRange(FlatBufferBuilder builder, int showRange)
	{
		builder.AddInt(1, showRange, 0);
	}

	public static void AddHideRange(FlatBufferBuilder builder, int hideRange)
	{
		builder.AddInt(2, hideRange, 0);
	}

	public static void AddIcon(FlatBufferBuilder builder, StringOffset iconOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, iconOffset.Value, 0);
	}

	public static void AddIconOffset(FlatBufferBuilder builder, Offset<IVectorInfo> iconOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, iconOffsetOffset.Value, 0);
	}

	public static Offset<IStealthNearbyTracking> EndIStealthNearbyTracking(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStealthNearbyTracking>(builder.EndTable());
	}

	public IStealthNearbyTrackingT UnPack()
	{
		IStealthNearbyTrackingT stealthNearbyTrackingT = new IStealthNearbyTrackingT();
		UnPackTo(stealthNearbyTrackingT);
		return stealthNearbyTrackingT;
	}

	public void UnPackTo(IStealthNearbyTrackingT _o)
	{
		_o.Type = Type;
		_o.ShowRange = ShowRange;
		_o.HideRange = HideRange;
		_o.Icon = Icon;
		_o.IconOffset = (IconOffset.HasValue ? IconOffset.Value.UnPack() : null);
	}

	public static Offset<IStealthNearbyTracking> Pack(FlatBufferBuilder builder, IStealthNearbyTrackingT _o)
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
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset iconOffset = ((_o.Icon == null) ? default(StringOffset) : builder.CreateString(_o.Icon));
		Offset<IVectorInfo> iconOffsetOffset = ((_o.IconOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.IconOffset));
		return CreateIStealthNearbyTracking(builder, _o.Type, _o.ShowRange, _o.HideRange, iconOffset, iconOffsetOffset);
	}
}
