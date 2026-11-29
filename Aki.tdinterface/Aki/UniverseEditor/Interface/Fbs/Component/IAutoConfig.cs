using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAutoConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsCircle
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

	public int Interval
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

	public static IAutoConfig GetRootAsIAutoConfig(ByteBuffer _bb)
	{
		return GetRootAsIAutoConfig(_bb, default);
	}

	public static IAutoConfig GetRootAsIAutoConfig(ByteBuffer _bb, IAutoConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAutoConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAutoConfig> CreateIAutoConfig(FlatBufferBuilder builder, bool IsCircle = false, int Interval = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddInterval(builder, Interval);
		AddIsCircle(builder, IsCircle);
		return EndIAutoConfig(builder);
	}

	public static void StartIAutoConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddIsCircle(FlatBufferBuilder builder, bool isCircle)
	{
		builder.AddBool(0, isCircle, false);
	}

	public static void AddInterval(FlatBufferBuilder builder, int interval)
	{
		builder.AddInt(1, interval, 0);
	}

	public static Offset<IAutoConfig> EndIAutoConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAutoConfig>(builder.EndTable());
	}

	public IAutoConfigT UnPack()
	{
		IAutoConfigT autoConfigT = new IAutoConfigT();
		UnPackTo(autoConfigT);
		return autoConfigT;
	}

	public void UnPackTo(IAutoConfigT _o)
	{
		_o.IsCircle = IsCircle;
		_o.Interval = Interval;
	}

	public static Offset<IAutoConfig> Pack(FlatBufferBuilder builder, IAutoConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAutoConfig(builder, _o.IsCircle, _o.Interval);
	}
}
