using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicLevelPlayRandomPointComponent : IFlatbufferObject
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

	public IDynamicLevelPlayDarkTide? DynamicLevelPlay
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IDynamicLevelPlayDarkTide).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IDynamicLevelPlayRandomPointComponent GetRootAsIDynamicLevelPlayRandomPointComponent(ByteBuffer _bb)
	{
		return GetRootAsIDynamicLevelPlayRandomPointComponent(_bb, default);
	}

	public static IDynamicLevelPlayRandomPointComponent GetRootAsIDynamicLevelPlayRandomPointComponent(ByteBuffer _bb, IDynamicLevelPlayRandomPointComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicLevelPlayRandomPointComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDynamicLevelPlayRandomPointComponent> CreateIDynamicLevelPlayRandomPointComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IDynamicLevelPlayDarkTide> DynamicLevelPlayOffset = default(Offset<IDynamicLevelPlayDarkTide>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDynamicLevelPlay(builder, DynamicLevelPlayOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIDynamicLevelPlayRandomPointComponent(builder);
	}

	public static void StartIDynamicLevelPlayRandomPointComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddDynamicLevelPlay(FlatBufferBuilder builder, Offset<IDynamicLevelPlayDarkTide> dynamicLevelPlayOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, dynamicLevelPlayOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IDynamicLevelPlayRandomPointComponent> EndIDynamicLevelPlayRandomPointComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicLevelPlayRandomPointComponent>(builder.EndTable());
	}

	public IDynamicLevelPlayRandomPointComponentT UnPack()
	{
		IDynamicLevelPlayRandomPointComponentT dynamicLevelPlayRandomPointComponentT = new IDynamicLevelPlayRandomPointComponentT();
		UnPackTo(dynamicLevelPlayRandomPointComponentT);
		return dynamicLevelPlayRandomPointComponentT;
	}

	public void UnPackTo(IDynamicLevelPlayRandomPointComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.DynamicLevelPlay = (DynamicLevelPlay.HasValue ? DynamicLevelPlay.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IDynamicLevelPlayRandomPointComponent> Pack(FlatBufferBuilder builder, IDynamicLevelPlayRandomPointComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDynamicLevelPlayDarkTide> dynamicLevelPlayOffset = ((_o.DynamicLevelPlay == null) ? default(Offset<IDynamicLevelPlayDarkTide>) : IDynamicLevelPlayDarkTide.Pack(builder, _o.DynamicLevelPlay));
		return CreateIDynamicLevelPlayRandomPointComponent(builder, _o.Disabled, dynamicLevelPlayOffset, _o.NullMask);
	}
}
