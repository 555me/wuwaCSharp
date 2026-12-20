using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneItemAiPatrolBySpline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESceneItemAiPatrolType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESceneItemAiPatrolType.ByGameTime;
			}
			return (ESceneItemAiPatrolType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Spline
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

	public static ISceneItemAiPatrolBySpline GetRootAsISceneItemAiPatrolBySpline(ByteBuffer _bb)
	{
		return GetRootAsISceneItemAiPatrolBySpline(_bb, default);
	}

	public static ISceneItemAiPatrolBySpline GetRootAsISceneItemAiPatrolBySpline(ByteBuffer _bb, ISceneItemAiPatrolBySpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneItemAiPatrolBySpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
