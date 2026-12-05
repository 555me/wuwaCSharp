using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWindSourceComponent : IFlatbufferObject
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

	public IWindDirectional? WindSource
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IWindDirectional).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IWindSourceComponent GetRootAsIWindSourceComponent(ByteBuffer _bb)
	{
		return GetRootAsIWindSourceComponent(_bb, default);
	}

	public static IWindSourceComponent GetRootAsIWindSourceComponent(ByteBuffer _bb, IWindSourceComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWindSourceComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWindSourceComponent> CreateIWindSourceComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IWindDirectional> WindSourceOffset = default(Offset<IWindDirectional>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddWindSource(builder, WindSourceOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIWindSourceComponent(builder);
	}

	public static void StartIWindSourceComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddWindSource(FlatBufferBuilder builder, Offset<IWindDirectional> windSourceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, windSourceOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IWindSourceComponent> EndIWindSourceComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWindSourceComponent>(builder.EndTable());
	}

	public IWindSourceComponentT UnPack()
	{
		IWindSourceComponentT windSourceComponentT = new IWindSourceComponentT();
		UnPackTo(windSourceComponentT);
		return windSourceComponentT;
	}

	public void UnPackTo(IWindSourceComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.WindSource = (WindSource.HasValue ? WindSource.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IWindSourceComponent> Pack(FlatBufferBuilder builder, IWindSourceComponentT _o)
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
		Offset<IWindDirectional> windSourceOffset = ((_o.WindSource == null) ? default(Offset<IWindDirectional>) : IWindDirectional.Pack(builder, _o.WindSource));
		return CreateIWindSourceComponent(builder, _o.Disabled, windSourceOffset, _o.NullMask);
	}
}
