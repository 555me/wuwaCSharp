using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetBehaviorPaused : IFlatbufferObject
{
	private Struct __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsPaused => __p.bb.Get(__p.bb_pos) != 0;

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Struct(_i, _bb);
	}

	public ISetBehaviorPaused __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetBehaviorPaused> CreateISetBehaviorPaused(FlatBufferBuilder builder, bool IsPaused)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		builder.Prep(1, 1);
		builder.PutBool(IsPaused);
		return new Offset<ISetBehaviorPaused>(builder.Offset);
	}

	public ISetBehaviorPausedT UnPack()
	{
		ISetBehaviorPausedT setBehaviorPausedT = new ISetBehaviorPausedT();
		UnPackTo(setBehaviorPausedT);
		return setBehaviorPausedT;
	}

	public void UnPackTo(ISetBehaviorPausedT _o)
	{
		_o.IsPaused = IsPaused;
	}

	public static Offset<ISetBehaviorPaused> Pack(FlatBufferBuilder builder, ISetBehaviorPausedT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetBehaviorPaused(builder, _o.IsPaused);
	}
}
