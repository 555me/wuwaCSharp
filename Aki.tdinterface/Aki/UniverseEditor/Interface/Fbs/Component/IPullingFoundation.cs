using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPullingFoundation : IFlatbufferObject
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

	public IPullingCategoryMatchingFoundation? Config
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPullingCategoryMatchingFoundation).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IPullingFoundation GetRootAsIPullingFoundation(ByteBuffer _bb)
	{
		return GetRootAsIPullingFoundation(_bb, default);
	}

	public static IPullingFoundation GetRootAsIPullingFoundation(ByteBuffer _bb, IPullingFoundation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPullingFoundation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPullingFoundation> CreateIPullingFoundation(FlatBufferBuilder builder, bool Disabled = false, Offset<IPullingCategoryMatchingFoundation> ConfigOffset = default(Offset<IPullingCategoryMatchingFoundation>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddConfig(builder, ConfigOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIPullingFoundation(builder);
	}

	public static void StartIPullingFoundation(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddConfig(FlatBufferBuilder builder, Offset<IPullingCategoryMatchingFoundation> configOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, configOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IPullingFoundation> EndIPullingFoundation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPullingFoundation>(builder.EndTable());
	}

	public IPullingFoundationT UnPack()
	{
		IPullingFoundationT pullingFoundationT = new IPullingFoundationT();
		UnPackTo(pullingFoundationT);
		return pullingFoundationT;
	}

	public void UnPackTo(IPullingFoundationT _o)
	{
		_o.Disabled = Disabled;
		_o.Config = (Config.HasValue ? Config.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IPullingFoundation> Pack(FlatBufferBuilder builder, IPullingFoundationT _o)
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
		Offset<IPullingCategoryMatchingFoundation> configOffset = ((_o.Config == null) ? default(Offset<IPullingCategoryMatchingFoundation>) : IPullingCategoryMatchingFoundation.Pack(builder, _o.Config));
		return CreateIPullingFoundation(builder, _o.Disabled, configOffset, _o.NullMask);
	}
}
