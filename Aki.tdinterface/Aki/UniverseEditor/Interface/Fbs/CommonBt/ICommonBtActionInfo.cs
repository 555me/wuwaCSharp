using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public struct ICommonBtActionInfo : IFlatbufferObject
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

	public IActionInfo? Action
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IActionInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICommonBtActionInfo GetRootAsICommonBtActionInfo(ByteBuffer _bb)
	{
		return GetRootAsICommonBtActionInfo(_bb, default);
	}

	public static ICommonBtActionInfo GetRootAsICommonBtActionInfo(ByteBuffer _bb, ICommonBtActionInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonBtActionInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICommonBtActionInfo> CreateICommonBtActionInfo(FlatBufferBuilder builder, int TaskId = 0, Offset<IActionInfo> ActionOffset = default(Offset<IActionInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAction(builder, ActionOffset);
		AddTaskId(builder, TaskId);
		return EndICommonBtActionInfo(builder);
	}

	public static void StartICommonBtActionInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTaskId(FlatBufferBuilder builder, int taskId)
	{
		builder.AddInt(0, taskId, 0);
	}

	public static void AddAction(FlatBufferBuilder builder, Offset<IActionInfo> actionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, actionOffset.Value, 0);
	}

	public static Offset<ICommonBtActionInfo> EndICommonBtActionInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonBtActionInfo>(builder.EndTable());
	}

	public ICommonBtActionInfoT UnPack()
	{
		ICommonBtActionInfoT commonBtActionInfoT = new ICommonBtActionInfoT();
		UnPackTo(commonBtActionInfoT);
		return commonBtActionInfoT;
	}

	public void UnPackTo(ICommonBtActionInfoT _o)
	{
		_o.TaskId = TaskId;
		_o.Action = (Action.HasValue ? Action.Value.UnPack() : null);
	}

	public static Offset<ICommonBtActionInfo> Pack(FlatBufferBuilder builder, ICommonBtActionInfoT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IActionInfo> actionOffset = ((_o.Action == null) ? default(Offset<IActionInfo>) : IActionInfo.Pack(builder, _o.Action));
		return CreateICommonBtActionInfo(builder, _o.TaskId, actionOffset);
	}
}
