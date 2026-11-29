using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ISunSpiritProcess : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int LauncherId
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

	public bool IsRecycle
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static ISunSpiritProcess GetRootAsISunSpiritProcess(ByteBuffer _bb)
	{
		return GetRootAsISunSpiritProcess(_bb, default);
	}

	public static ISunSpiritProcess GetRootAsISunSpiritProcess(ByteBuffer _bb, ISunSpiritProcess obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISunSpiritProcess __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISunSpiritProcess> CreateISunSpiritProcess(FlatBufferBuilder builder, int LauncherId = 0, bool IsRecycle = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddLauncherId(builder, LauncherId);
		AddNullMask(builder, NullMask);
		AddIsRecycle(builder, IsRecycle);
		return EndISunSpiritProcess(builder);
	}

	public static void StartISunSpiritProcess(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddLauncherId(FlatBufferBuilder builder, int launcherId)
	{
		builder.AddInt(0, launcherId, 0);
	}

	public static void AddIsRecycle(FlatBufferBuilder builder, bool isRecycle)
	{
		builder.AddBool(1, isRecycle, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ISunSpiritProcess> EndISunSpiritProcess(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISunSpiritProcess>(builder.EndTable());
	}

	public ISunSpiritProcessT UnPack()
	{
		ISunSpiritProcessT sunSpiritProcessT = new ISunSpiritProcessT();
		UnPackTo(sunSpiritProcessT);
		return sunSpiritProcessT;
	}

	public void UnPackTo(ISunSpiritProcessT _o)
	{
		_o.LauncherId = LauncherId;
		_o.IsRecycle = IsRecycle;
		_o.NullMask = NullMask;
	}

	public static Offset<ISunSpiritProcess> Pack(FlatBufferBuilder builder, ISunSpiritProcessT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISunSpiritProcess(builder, _o.LauncherId, _o.IsRecycle, _o.NullMask);
	}
}
