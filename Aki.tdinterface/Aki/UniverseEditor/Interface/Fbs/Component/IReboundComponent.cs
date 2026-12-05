using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IReboundComponent : IFlatbufferObject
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

	public long BulletId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public IForwardFrontRebound? Option
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IForwardFrontRebound).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IReboundComponent GetRootAsIReboundComponent(ByteBuffer _bb)
	{
		return GetRootAsIReboundComponent(_bb, default);
	}

	public static IReboundComponent GetRootAsIReboundComponent(ByteBuffer _bb, IReboundComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReboundComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IReboundComponent> CreateIReboundComponent(FlatBufferBuilder builder, bool Disabled = false, long BulletId = 0L, Offset<IForwardFrontRebound> OptionOffset = default(Offset<IForwardFrontRebound>), byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddBulletId(builder, BulletId);
		AddOption(builder, OptionOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIReboundComponent(builder);
	}

	public static void StartIReboundComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddBulletId(FlatBufferBuilder builder, long bulletId)
	{
		builder.AddLong(1, bulletId, 0L);
	}

	public static void AddOption(FlatBufferBuilder builder, Offset<IForwardFrontRebound> optionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, optionOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IReboundComponent> EndIReboundComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReboundComponent>(builder.EndTable());
	}

	public IReboundComponentT UnPack()
	{
		IReboundComponentT reboundComponentT = new IReboundComponentT();
		UnPackTo(reboundComponentT);
		return reboundComponentT;
	}

	public void UnPackTo(IReboundComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.BulletId = BulletId;
		_o.Option = (Option.HasValue ? Option.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IReboundComponent> Pack(FlatBufferBuilder builder, IReboundComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IForwardFrontRebound> optionOffset = ((_o.Option == null) ? default(Offset<IForwardFrontRebound>) : IForwardFrontRebound.Pack(builder, _o.Option));
		return CreateIReboundComponent(builder, _o.Disabled, _o.BulletId, optionOffset, _o.NullMask);
	}
}
