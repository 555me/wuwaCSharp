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
}
