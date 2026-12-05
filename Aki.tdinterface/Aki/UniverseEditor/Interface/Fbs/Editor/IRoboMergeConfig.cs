using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IRoboMergeConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string WorkspaceBranch
	{
		get
		{
			int num = __p.__offset(4);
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

	public static IRoboMergeConfig GetRootAsIRoboMergeConfig(ByteBuffer _bb)
	{
		return GetRootAsIRoboMergeConfig(_bb, default);
	}

	public static IRoboMergeConfig GetRootAsIRoboMergeConfig(ByteBuffer _bb, IRoboMergeConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoboMergeConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetWorkspaceBranchBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetWorkspaceBranchArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IRoboMergeConfig> CreateIRoboMergeConfig(FlatBufferBuilder builder, StringOffset WorkspaceBranchOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddWorkspaceBranch(builder, WorkspaceBranchOffset);
		return EndIRoboMergeConfig(builder);
	}

	public static void StartIRoboMergeConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddWorkspaceBranch(FlatBufferBuilder builder, StringOffset workspaceBranchOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, workspaceBranchOffset.Value, 0);
	}

	public static Offset<IRoboMergeConfig> EndIRoboMergeConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoboMergeConfig>(builder.EndTable());
	}

	public IRoboMergeConfigT UnPack()
	{
		IRoboMergeConfigT roboMergeConfigT = new IRoboMergeConfigT();
		UnPackTo(roboMergeConfigT);
		return roboMergeConfigT;
	}

	public void UnPackTo(IRoboMergeConfigT _o)
	{
		_o.WorkspaceBranch = WorkspaceBranch;
	}

	public static Offset<IRoboMergeConfig> Pack(FlatBufferBuilder builder, IRoboMergeConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset workspaceBranchOffset = ((_o.WorkspaceBranch == null) ? default(StringOffset) : builder.CreateString(_o.WorkspaceBranch));
		return CreateIRoboMergeConfig(builder, workspaceBranchOffset);
	}
}
