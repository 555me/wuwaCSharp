using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPulseDeviceFoundation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EItemFoundation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EItemFoundation.CategoryMatching;
			}
			return (EItemFoundation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPulseDeviceFoundation GetRootAsIPulseDeviceFoundation(ByteBuffer _bb)
	{
		return GetRootAsIPulseDeviceFoundation(_bb, default);
	}

	public static IPulseDeviceFoundation GetRootAsIPulseDeviceFoundation(ByteBuffer _bb, IPulseDeviceFoundation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPulseDeviceFoundation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPulseDeviceFoundation> CreateIPulseDeviceFoundation(FlatBufferBuilder builder, EItemFoundation Type = EItemFoundation.CategoryMatching)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPulseDeviceFoundation(builder);
	}

	public static void StartIPulseDeviceFoundation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EItemFoundation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPulseDeviceFoundation> EndIPulseDeviceFoundation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPulseDeviceFoundation>(builder.EndTable());
	}

	public IPulseDeviceFoundationT UnPack()
	{
		IPulseDeviceFoundationT pulseDeviceFoundationT = new IPulseDeviceFoundationT();
		UnPackTo(pulseDeviceFoundationT);
		return pulseDeviceFoundationT;
	}

	public void UnPackTo(IPulseDeviceFoundationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPulseDeviceFoundation> Pack(FlatBufferBuilder builder, IPulseDeviceFoundationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPulseDeviceFoundation(builder, _o.Type);
	}
}
