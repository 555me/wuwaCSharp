using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlotModeUiStyleBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlotModeUiStyleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlotModeUiStyleType.LevelD;
			}
			return (EPlotModeUiStyleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlotModeUiStyleBase GetRootAsIPlotModeUiStyleBase(ByteBuffer _bb)
	{
		return GetRootAsIPlotModeUiStyleBase(_bb, default);
	}

	public static IPlotModeUiStyleBase GetRootAsIPlotModeUiStyleBase(ByteBuffer _bb, IPlotModeUiStyleBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlotModeUiStyleBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlotModeUiStyleBase> CreateIPlotModeUiStyleBase(FlatBufferBuilder builder, EPlotModeUiStyleType Type = EPlotModeUiStyleType.LevelD)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPlotModeUiStyleBase(builder);
	}

	public static void StartIPlotModeUiStyleBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPlotModeUiStyleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPlotModeUiStyleBase> EndIPlotModeUiStyleBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlotModeUiStyleBase>(builder.EndTable());
	}

	public IPlotModeUiStyleBaseT UnPack()
	{
		IPlotModeUiStyleBaseT plotModeUiStyleBaseT = new IPlotModeUiStyleBaseT();
		UnPackTo(plotModeUiStyleBaseT);
		return plotModeUiStyleBaseT;
	}

	public void UnPackTo(IPlotModeUiStyleBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPlotModeUiStyleBase> Pack(FlatBufferBuilder builder, IPlotModeUiStyleBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlotModeUiStyleBase(builder, _o.Type);
	}
}
