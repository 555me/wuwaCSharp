using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct IActorRefVolume : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETriggerShape Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETriggerShape.Box;
			}
			return (ETriggerShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IActorRefVolume GetRootAsIActorRefVolume(ByteBuffer _bb)
	{
		return GetRootAsIActorRefVolume(_bb, default);
	}

	public static IActorRefVolume GetRootAsIActorRefVolume(ByteBuffer _bb, IActorRefVolume obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorRefVolume __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
