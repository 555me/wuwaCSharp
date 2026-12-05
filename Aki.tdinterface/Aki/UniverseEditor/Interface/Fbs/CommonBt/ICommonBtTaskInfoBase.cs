using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public struct ICommonBtTaskInfoBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TaskId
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

	public static ICommonBtTaskInfoBase GetRootAsICommonBtTaskInfoBase(ByteBuffer _bb)
	{
		return GetRootAsICommonBtTaskInfoBase(_bb, default);
	}

	public static ICommonBtTaskInfoBase GetRootAsICommonBtTaskInfoBase(ByteBuffer _bb, ICommonBtTaskInfoBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonBtTaskInfoBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICommonBtTaskInfoBase> CreateICommonBtTaskInfoBase(FlatBufferBuilder builder, int TaskId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddTaskId(builder, TaskId);
		return EndICommonBtTaskInfoBase(builder);
	}

	public static void StartICommonBtTaskInfoBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddTaskId(FlatBufferBuilder builder, int taskId)
	{
		builder.AddInt(0, taskId, 0);
	}

	public static Offset<ICommonBtTaskInfoBase> EndICommonBtTaskInfoBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonBtTaskInfoBase>(builder.EndTable());
	}

	public ICommonBtTaskInfoBaseT UnPack()
	{
		ICommonBtTaskInfoBaseT commonBtTaskInfoBaseT = new ICommonBtTaskInfoBaseT();
		UnPackTo(commonBtTaskInfoBaseT);
		return commonBtTaskInfoBaseT;
	}

	public void UnPackTo(ICommonBtTaskInfoBaseT _o)
	{
		_o.TaskId = TaskId;
	}

	public static Offset<ICommonBtTaskInfoBase> Pack(FlatBufferBuilder builder, ICommonBtTaskInfoBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICommonBtTaskInfoBase(builder, _o.TaskId);
	}
}
