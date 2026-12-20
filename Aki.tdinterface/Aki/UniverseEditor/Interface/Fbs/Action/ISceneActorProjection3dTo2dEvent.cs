using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISceneActorProjection3dTo2dEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESceneActorEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESceneActorEventType.PlayMusicPlants;
			}
			return (ESceneActorEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IActorRef? BpActor
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IActorRef).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IActorRef? PPVolume
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IActorRef).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ISceneActorProjection3dTo2dEvent GetRootAsISceneActorProjection3dTo2dEvent(ByteBuffer _bb)
	{
		return GetRootAsISceneActorProjection3dTo2dEvent(_bb, default);
	}

	public static ISceneActorProjection3dTo2dEvent GetRootAsISceneActorProjection3dTo2dEvent(ByteBuffer _bb, ISceneActorProjection3dTo2dEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneActorProjection3dTo2dEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
