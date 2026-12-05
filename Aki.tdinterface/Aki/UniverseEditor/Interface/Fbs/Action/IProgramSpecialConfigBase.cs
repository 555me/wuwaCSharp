using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IProgramSpecialConfigBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlayMovieProgramSpecialConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial;
			}
			return (EPlayMovieProgramSpecialConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IProgramSpecialConfigBase GetRootAsIProgramSpecialConfigBase(ByteBuffer _bb)
	{
		return GetRootAsIProgramSpecialConfigBase(_bb, default);
	}

	public static IProgramSpecialConfigBase GetRootAsIProgramSpecialConfigBase(ByteBuffer _bb, IProgramSpecialConfigBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProgramSpecialConfigBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IProgramSpecialConfigBase> CreateIProgramSpecialConfigBase(FlatBufferBuilder builder, EPlayMovieProgramSpecialConfigType Type = EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIProgramSpecialConfigBase(builder);
	}

	public static void StartIProgramSpecialConfigBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPlayMovieProgramSpecialConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IProgramSpecialConfigBase> EndIProgramSpecialConfigBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IProgramSpecialConfigBase>(builder.EndTable());
	}

	public IProgramSpecialConfigBaseT UnPack()
	{
		IProgramSpecialConfigBaseT programSpecialConfigBaseT = new IProgramSpecialConfigBaseT();
		UnPackTo(programSpecialConfigBaseT);
		return programSpecialConfigBaseT;
	}

	public void UnPackTo(IProgramSpecialConfigBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IProgramSpecialConfigBase> Pack(FlatBufferBuilder builder, IProgramSpecialConfigBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIProgramSpecialConfigBase(builder, _o.Type);
	}
}
