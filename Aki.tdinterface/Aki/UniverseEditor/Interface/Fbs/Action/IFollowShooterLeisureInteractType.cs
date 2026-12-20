using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFollowShooterLeisureInteractType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFollowShooterLeisureInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFollowShooterLeisureInteractType.ResetToPlayer;
			}
			return (EFollowShooterLeisureInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IFollowShooterLeisureInteractType GetRootAsIFollowShooterLeisureInteractType(ByteBuffer _bb)
	{
		return GetRootAsIFollowShooterLeisureInteractType(_bb, default);
	}

	public static IFollowShooterLeisureInteractType GetRootAsIFollowShooterLeisureInteractType(ByteBuffer _bb, IFollowShooterLeisureInteractType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowShooterLeisureInteractType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
