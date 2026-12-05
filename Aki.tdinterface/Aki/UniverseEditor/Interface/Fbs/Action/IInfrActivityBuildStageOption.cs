using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInfrActivityBuildStageOption : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInfrActivityBuildStageType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInfrActivityBuildStageType.Infrastructure;
			}
			return (EInfrActivityBuildStageType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInfrActivityBuildStageOption GetRootAsIInfrActivityBuildStageOption(ByteBuffer _bb)
	{
		return GetRootAsIInfrActivityBuildStageOption(_bb, default);
	}

	public static IInfrActivityBuildStageOption GetRootAsIInfrActivityBuildStageOption(ByteBuffer _bb, IInfrActivityBuildStageOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInfrActivityBuildStageOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInfrActivityBuildStageOption> CreateIInfrActivityBuildStageOption(FlatBufferBuilder builder, EInfrActivityBuildStageType Type = EInfrActivityBuildStageType.Infrastructure)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIInfrActivityBuildStageOption(builder);
	}

	public static void StartIInfrActivityBuildStageOption(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInfrActivityBuildStageType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IInfrActivityBuildStageOption> EndIInfrActivityBuildStageOption(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInfrActivityBuildStageOption>(builder.EndTable());
	}

	public IInfrActivityBuildStageOptionT UnPack()
	{
		IInfrActivityBuildStageOptionT infrActivityBuildStageOptionT = new IInfrActivityBuildStageOptionT();
		UnPackTo(infrActivityBuildStageOptionT);
		return infrActivityBuildStageOptionT;
	}

	public void UnPackTo(IInfrActivityBuildStageOptionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IInfrActivityBuildStageOption> Pack(FlatBufferBuilder builder, IInfrActivityBuildStageOptionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInfrActivityBuildStageOption(builder, _o.Type);
	}
}
