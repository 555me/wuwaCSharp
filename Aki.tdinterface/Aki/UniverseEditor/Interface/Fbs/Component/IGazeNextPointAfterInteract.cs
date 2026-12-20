using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGazeNextPointAfterInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IGazeCondition? GazeCondition
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IGazeCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IGazePerformance? GazePerformance
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IGazePerformance).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IGazeNextPointAfterInteract GetRootAsIGazeNextPointAfterInteract(ByteBuffer _bb)
	{
		return GetRootAsIGazeNextPointAfterInteract(_bb, default);
	}

	public static IGazeNextPointAfterInteract GetRootAsIGazeNextPointAfterInteract(ByteBuffer _bb, IGazeNextPointAfterInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGazeNextPointAfterInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
