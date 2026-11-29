using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICloseFlowTemplate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsResetPosition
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

	public IEndState? EndState
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IEndState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool ExitFilmAspectRatio
	{
		get
		{
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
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

	public static ICloseFlowTemplate GetRootAsICloseFlowTemplate(ByteBuffer _bb)
	{
		return GetRootAsICloseFlowTemplate(_bb, default);
	}

	public static ICloseFlowTemplate GetRootAsICloseFlowTemplate(ByteBuffer _bb, ICloseFlowTemplate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICloseFlowTemplate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICloseFlowTemplate> CreateICloseFlowTemplate(FlatBufferBuilder builder, bool IsResetPosition = false, Offset<IEndState> EndStateOffset = default(Offset<IEndState>), bool ExitFilmAspectRatio = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEndState(builder, EndStateOffset);
		AddNullMask(builder, NullMask);
		AddExitFilmAspectRatio(builder, ExitFilmAspectRatio);
		AddIsResetPosition(builder, IsResetPosition);
		return EndICloseFlowTemplate(builder);
	}

	public static void StartICloseFlowTemplate(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddIsResetPosition(FlatBufferBuilder builder, bool isResetPosition)
	{
		builder.AddBool(0, isResetPosition, false);
	}

	public static void AddEndState(FlatBufferBuilder builder, Offset<IEndState> endStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, endStateOffset.Value, 0);
	}

	public static void AddExitFilmAspectRatio(FlatBufferBuilder builder, bool exitFilmAspectRatio)
	{
		builder.AddBool(2, exitFilmAspectRatio, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ICloseFlowTemplate> EndICloseFlowTemplate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICloseFlowTemplate>(builder.EndTable());
	}

	public ICloseFlowTemplateT UnPack()
	{
		ICloseFlowTemplateT closeFlowTemplateT = new ICloseFlowTemplateT();
		UnPackTo(closeFlowTemplateT);
		return closeFlowTemplateT;
	}

	public void UnPackTo(ICloseFlowTemplateT _o)
	{
		_o.IsResetPosition = IsResetPosition;
		_o.EndState = (EndState.HasValue ? EndState.Value.UnPack() : null);
		_o.ExitFilmAspectRatio = ExitFilmAspectRatio;
		_o.NullMask = NullMask;
	}

	public static Offset<ICloseFlowTemplate> Pack(FlatBufferBuilder builder, ICloseFlowTemplateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEndState> endStateOffset = ((_o.EndState == null) ? default(Offset<IEndState>) : IEndState.Pack(builder, _o.EndState));
		return CreateICloseFlowTemplate(builder, _o.IsResetPosition, endStateOffset, _o.ExitFilmAspectRatio, _o.NullMask);
	}
}
