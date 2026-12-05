using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISubPlotModePromptWithProfilePic : IFlatbufferObject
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

	public static ISubPlotModePromptWithProfilePic GetRootAsISubPlotModePromptWithProfilePic(ByteBuffer _bb)
	{
		return GetRootAsISubPlotModePromptWithProfilePic(_bb, default);
	}

	public static ISubPlotModePromptWithProfilePic GetRootAsISubPlotModePromptWithProfilePic(ByteBuffer _bb, ISubPlotModePromptWithProfilePic obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISubPlotModePromptWithProfilePic __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISubPlotModePromptWithProfilePic> CreateISubPlotModePromptWithProfilePic(FlatBufferBuilder builder, ESubPlotModeType Type = ESubPlotModeType.PromptWithProfilePic)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISubPlotModePromptWithProfilePic(builder);
	}

	public static void StartISubPlotModePromptWithProfilePic(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESubPlotModeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISubPlotModePromptWithProfilePic> EndISubPlotModePromptWithProfilePic(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISubPlotModePromptWithProfilePic>(builder.EndTable());
	}

	public ISubPlotModePromptWithProfilePicT UnPack()
	{
		ISubPlotModePromptWithProfilePicT subPlotModePromptWithProfilePicT = new ISubPlotModePromptWithProfilePicT();
		UnPackTo(subPlotModePromptWithProfilePicT);
		return subPlotModePromptWithProfilePicT;
	}

	public void UnPackTo(ISubPlotModePromptWithProfilePicT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISubPlotModePromptWithProfilePic> Pack(FlatBufferBuilder builder, ISubPlotModePromptWithProfilePicT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISubPlotModePromptWithProfilePic(builder, _o.Type);
	}
}
