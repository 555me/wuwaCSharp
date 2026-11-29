using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITimeLimitOptionGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ITimeLimitOptionGroupDefault? Style
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ITimeLimitOptionGroupDefault).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITimeLimitOptionGroup GetRootAsITimeLimitOptionGroup(ByteBuffer _bb)
	{
		return GetRootAsITimeLimitOptionGroup(_bb, default);
	}

	public static ITimeLimitOptionGroup GetRootAsITimeLimitOptionGroup(ByteBuffer _bb, ITimeLimitOptionGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeLimitOptionGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimeLimitOptionGroup> CreateITimeLimitOptionGroup(FlatBufferBuilder builder, Offset<ITimeLimitOptionGroupDefault> StyleOffset = default(Offset<ITimeLimitOptionGroupDefault>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddStyle(builder, StyleOffset);
		return EndITimeLimitOptionGroup(builder);
	}

	public static void StartITimeLimitOptionGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddStyle(FlatBufferBuilder builder, Offset<ITimeLimitOptionGroupDefault> styleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, styleOffset.Value, 0);
	}

	public static Offset<ITimeLimitOptionGroup> EndITimeLimitOptionGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeLimitOptionGroup>(builder.EndTable());
	}

	public ITimeLimitOptionGroupT UnPack()
	{
		ITimeLimitOptionGroupT timeLimitOptionGroupT = new ITimeLimitOptionGroupT();
		UnPackTo(timeLimitOptionGroupT);
		return timeLimitOptionGroupT;
	}

	public void UnPackTo(ITimeLimitOptionGroupT _o)
	{
		_o.Style = (Style.HasValue ? Style.Value.UnPack() : null);
	}

	public static Offset<ITimeLimitOptionGroup> Pack(FlatBufferBuilder builder, ITimeLimitOptionGroupT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITimeLimitOptionGroupDefault> styleOffset = ((_o.Style == null) ? default(Offset<ITimeLimitOptionGroupDefault>) : ITimeLimitOptionGroupDefault.Pack(builder, _o.Style));
		return CreateITimeLimitOptionGroup(builder, styleOffset);
	}
}
