using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IEditorRestartInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsRestarting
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

	public bool IsUseIdleLoad
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TEditorRestartReason Reason
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TEditorRestartReason.ChangeMap;
			}
			return (TEditorRestartReason)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public long Timestamp
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEditorRestartInfo GetRootAsIEditorRestartInfo(ByteBuffer _bb)
	{
		return GetRootAsIEditorRestartInfo(_bb, default);
	}

	public static IEditorRestartInfo GetRootAsIEditorRestartInfo(ByteBuffer _bb, IEditorRestartInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEditorRestartInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEditorRestartInfo> CreateIEditorRestartInfo(FlatBufferBuilder builder, bool IsRestarting = false, bool IsUseIdleLoad = false, TEditorRestartReason Reason = TEditorRestartReason.ChangeMap, long Timestamp = 0L)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTimestamp(builder, Timestamp);
		AddReason(builder, Reason);
		AddIsUseIdleLoad(builder, IsUseIdleLoad);
		AddIsRestarting(builder, IsRestarting);
		return EndIEditorRestartInfo(builder);
	}

	public static void StartIEditorRestartInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddIsRestarting(FlatBufferBuilder builder, bool isRestarting)
	{
		builder.AddBool(0, isRestarting, false);
	}

	public static void AddIsUseIdleLoad(FlatBufferBuilder builder, bool isUseIdleLoad)
	{
		builder.AddBool(1, isUseIdleLoad, false);
	}

	public static void AddReason(FlatBufferBuilder builder, TEditorRestartReason reason)
	{
		builder.AddByte(2, (byte)reason, (byte)0);
	}

	public static void AddTimestamp(FlatBufferBuilder builder, long timestamp)
	{
		builder.AddLong(3, timestamp, 0L);
	}

	public static Offset<IEditorRestartInfo> EndIEditorRestartInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEditorRestartInfo>(builder.EndTable());
	}

	public IEditorRestartInfoT UnPack()
	{
		IEditorRestartInfoT editorRestartInfoT = new IEditorRestartInfoT();
		UnPackTo(editorRestartInfoT);
		return editorRestartInfoT;
	}

	public void UnPackTo(IEditorRestartInfoT _o)
	{
		_o.IsRestarting = IsRestarting;
		_o.IsUseIdleLoad = IsUseIdleLoad;
		_o.Reason = Reason;
		_o.Timestamp = Timestamp;
	}

	public static Offset<IEditorRestartInfo> Pack(FlatBufferBuilder builder, IEditorRestartInfoT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEditorRestartInfo(builder, _o.IsRestarting, _o.IsUseIdleLoad, _o.Reason, _o.Timestamp);
	}
}
