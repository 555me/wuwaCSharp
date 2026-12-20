using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IVisionSystemQuestSetActivated : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisionSystemQuestType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisionSystemQuestType.HasVisionGetTargetLevel;
			}
			return (EVisionSystemQuestType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EVisionSetType SetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EVisionSetType.None;
			}
			return (EVisionSetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IVisionSystemQuestSetActivated GetRootAsIVisionSystemQuestSetActivated(ByteBuffer _bb)
	{
		return GetRootAsIVisionSystemQuestSetActivated(_bb, default);
	}

	public static IVisionSystemQuestSetActivated GetRootAsIVisionSystemQuestSetActivated(ByteBuffer _bb, IVisionSystemQuestSetActivated obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisionSystemQuestSetActivated __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
