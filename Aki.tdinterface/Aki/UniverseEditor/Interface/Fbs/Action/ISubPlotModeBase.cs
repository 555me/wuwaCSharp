using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISubPlotModeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESubPlotModeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESubPlotModeType.PromptWithProfilePic;
			}
			return (ESubPlotModeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISubPlotModeBase GetRootAsISubPlotModeBase(ByteBuffer _bb)
	{
		return GetRootAsISubPlotModeBase(_bb, default);
	}

	public static ISubPlotModeBase GetRootAsISubPlotModeBase(ByteBuffer _bb, ISubPlotModeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISubPlotModeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISubPlotModeBase> CreateISubPlotModeBase(FlatBufferBuilder builder, ESubPlotModeType Type = ESubPlotModeType.PromptWithProfilePic)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISubPlotModeBase(builder);
	}

	public static void StartISubPlotModeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESubPlotModeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISubPlotModeBase> EndISubPlotModeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISubPlotModeBase>(builder.EndTable());
	}

	public ISubPlotModeBaseT UnPack()
	{
		ISubPlotModeBaseT subPlotModeBaseT = new ISubPlotModeBaseT();
		UnPackTo(subPlotModeBaseT);
		return subPlotModeBaseT;
	}

	public void UnPackTo(ISubPlotModeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISubPlotModeBase> Pack(FlatBufferBuilder builder, ISubPlotModeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISubPlotModeBase(builder, _o.Type);
	}
}
