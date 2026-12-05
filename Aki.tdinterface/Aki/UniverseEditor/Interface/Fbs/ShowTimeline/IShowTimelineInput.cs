using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public struct IShowTimelineInput : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowTimelineType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowTimelineType.Checkpoint;
			}
			return (EShowTimelineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int InputAction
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

	public EShowTimelineInputType InputType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EShowTimelineInputType.Press;
			}
			return (EShowTimelineInputType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IShowTimelineInput GetRootAsIShowTimelineInput(ByteBuffer _bb)
	{
		return GetRootAsIShowTimelineInput(_bb, default);
	}

	public static IShowTimelineInput GetRootAsIShowTimelineInput(ByteBuffer _bb, IShowTimelineInput obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTimelineInput __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IShowTimelineInput> CreateIShowTimelineInput(FlatBufferBuilder builder, EShowTimelineType Type = EShowTimelineType.Checkpoint, int InputAction = 0, EShowTimelineInputType InputType = EShowTimelineInputType.Press)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddInputAction(builder, InputAction);
		AddInputType(builder, InputType);
		AddType(builder, Type);
		return EndIShowTimelineInput(builder);
	}

	public static void StartIShowTimelineInput(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EShowTimelineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddInputAction(FlatBufferBuilder builder, int inputAction)
	{
		builder.AddInt(1, inputAction, 0);
	}

	public static void AddInputType(FlatBufferBuilder builder, EShowTimelineInputType inputType)
	{
		builder.AddByte(2, (byte)inputType, (byte)0);
	}

	public static Offset<IShowTimelineInput> EndIShowTimelineInput(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTimelineInput>(builder.EndTable());
	}

	public IShowTimelineInputT UnPack()
	{
		IShowTimelineInputT showTimelineInputT = new IShowTimelineInputT();
		UnPackTo(showTimelineInputT);
		return showTimelineInputT;
	}

	public void UnPackTo(IShowTimelineInputT _o)
	{
		_o.Type = Type;
		_o.InputAction = InputAction;
		_o.InputType = InputType;
	}

	public static Offset<IShowTimelineInput> Pack(FlatBufferBuilder builder, IShowTimelineInputT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIShowTimelineInput(builder, _o.Type, _o.InputAction, _o.InputType);
	}
}
