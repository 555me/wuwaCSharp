using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IWaveConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWaveConfig GetRootAsIWaveConfig(ByteBuffer _bb)
	{
		return GetRootAsIWaveConfig(_bb, default);
	}

	public static IWaveConfig GetRootAsIWaveConfig(ByteBuffer _bb, IWaveConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWaveConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWaveConfig> CreateIWaveConfig(FlatBufferBuilder builder, int Id = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddId(builder, Id);
		return EndIWaveConfig(builder);
	}

	public static void StartIWaveConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static Offset<IWaveConfig> EndIWaveConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWaveConfig>(builder.EndTable());
	}

	public IWaveConfigT UnPack()
	{
		IWaveConfigT waveConfigT = new IWaveConfigT();
		UnPackTo(waveConfigT);
		return waveConfigT;
	}

	public void UnPackTo(IWaveConfigT _o)
	{
		_o.Id = Id;
	}

	public static Offset<IWaveConfig> Pack(FlatBufferBuilder builder, IWaveConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWaveConfig(builder, _o.Id);
	}
}
