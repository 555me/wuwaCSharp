using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableAoiNotify : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAoiNotifyState State
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAoiNotifyState.Open;
			}
			return (EAoiNotifyState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnableAoiNotify GetRootAsIEnableAoiNotify(ByteBuffer _bb)
	{
		return GetRootAsIEnableAoiNotify(_bb, default);
	}

	public static IEnableAoiNotify GetRootAsIEnableAoiNotify(ByteBuffer _bb, IEnableAoiNotify obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableAoiNotify __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnableAoiNotify> CreateIEnableAoiNotify(FlatBufferBuilder builder, EAoiNotifyState State = EAoiNotifyState.Open)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddState(builder, State);
		return EndIEnableAoiNotify(builder);
	}

	public static void StartIEnableAoiNotify(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddState(FlatBufferBuilder builder, EAoiNotifyState state)
	{
		builder.AddByte(0, (byte)state, (byte)0);
	}

	public static Offset<IEnableAoiNotify> EndIEnableAoiNotify(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableAoiNotify>(builder.EndTable());
	}

	public IEnableAoiNotifyT UnPack()
	{
		IEnableAoiNotifyT enableAoiNotifyT = new IEnableAoiNotifyT();
		UnPackTo(enableAoiNotifyT);
		return enableAoiNotifyT;
	}

	public void UnPackTo(IEnableAoiNotifyT _o)
	{
		_o.State = State;
	}

	public static Offset<IEnableAoiNotify> Pack(FlatBufferBuilder builder, IEnableAoiNotifyT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnableAoiNotify(builder, _o.State);
	}
}
