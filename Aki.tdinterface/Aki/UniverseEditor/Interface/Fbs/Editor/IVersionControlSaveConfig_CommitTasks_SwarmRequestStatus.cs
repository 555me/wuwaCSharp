using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IVersionControlSaveConfig_CommitTasks_SwarmRequestStatus : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int SwarmState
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

	public string SwarmRequestInvalidMsg
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVersionControlSaveConfig_CommitTasks_SwarmRequestStatus GetRootAsIVersionControlSaveConfig_CommitTasks_SwarmRequestStatus(ByteBuffer _bb)
	{
		return GetRootAsIVersionControlSaveConfig_CommitTasks_SwarmRequestStatus(_bb, default);
	}

	public static IVersionControlSaveConfig_CommitTasks_SwarmRequestStatus GetRootAsIVersionControlSaveConfig_CommitTasks_SwarmRequestStatus(ByteBuffer _bb, IVersionControlSaveConfig_CommitTasks_SwarmRequestStatus obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVersionControlSaveConfig_CommitTasks_SwarmRequestStatus __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSwarmRequestInvalidMsgBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSwarmRequestInvalidMsgArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IVersionControlSaveConfig_CommitTasks_SwarmRequestStatus> CreateIVersionControlSaveConfig_CommitTasks_SwarmRequestStatus(FlatBufferBuilder builder, int SwarmState = 0, StringOffset SwarmRequestInvalidMsgOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSwarmRequestInvalidMsg(builder, SwarmRequestInvalidMsgOffset);
		AddSwarmState(builder, SwarmState);
		return EndIVersionControlSaveConfig_CommitTasks_SwarmRequestStatus(builder);
	}

	public static void StartIVersionControlSaveConfig_CommitTasks_SwarmRequestStatus(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddSwarmState(FlatBufferBuilder builder, int swarmState)
	{
		builder.AddInt(0, swarmState, 0);
	}

	public static void AddSwarmRequestInvalidMsg(FlatBufferBuilder builder, StringOffset swarmRequestInvalidMsgOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, swarmRequestInvalidMsgOffset.Value, 0);
	}

	public static Offset<IVersionControlSaveConfig_CommitTasks_SwarmRequestStatus> EndIVersionControlSaveConfig_CommitTasks_SwarmRequestStatus(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVersionControlSaveConfig_CommitTasks_SwarmRequestStatus>(builder.EndTable());
	}

	public IVersionControlSaveConfig_CommitTasks_SwarmRequestStatusT UnPack()
	{
		IVersionControlSaveConfig_CommitTasks_SwarmRequestStatusT versionControlSaveConfig_CommitTasks_SwarmRequestStatusT = new IVersionControlSaveConfig_CommitTasks_SwarmRequestStatusT();
		UnPackTo(versionControlSaveConfig_CommitTasks_SwarmRequestStatusT);
		return versionControlSaveConfig_CommitTasks_SwarmRequestStatusT;
	}

	public void UnPackTo(IVersionControlSaveConfig_CommitTasks_SwarmRequestStatusT _o)
	{
		_o.SwarmState = SwarmState;
		_o.SwarmRequestInvalidMsg = SwarmRequestInvalidMsg;
	}

	public static Offset<IVersionControlSaveConfig_CommitTasks_SwarmRequestStatus> Pack(FlatBufferBuilder builder, IVersionControlSaveConfig_CommitTasks_SwarmRequestStatusT _o)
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
		StringOffset swarmRequestInvalidMsgOffset = ((_o.SwarmRequestInvalidMsg == null) ? default(StringOffset) : builder.CreateString(_o.SwarmRequestInvalidMsg));
		return CreateIVersionControlSaveConfig_CommitTasks_SwarmRequestStatus(builder, _o.SwarmState, swarmRequestInvalidMsgOffset);
	}
}
