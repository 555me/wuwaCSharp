using Aki.UniverseEditor.Interface.Fbs.Component;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Online;

public struct IOfflineEntityComponentConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ComponentsLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IOfflineEntityComponentConfig GetRootAsIOfflineEntityComponentConfig(ByteBuffer _bb)
	{
		return GetRootAsIOfflineEntityComponentConfig(_bb, default);
	}

	public static IOfflineEntityComponentConfig GetRootAsIOfflineEntityComponentConfig(ByteBuffer _bb, IOfflineEntityComponentConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOfflineEntityComponentConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public EComponent Components(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return EComponent.AirWallSpawnerComponent;
		}
		return (EComponent)__p.bb.Get(__p.__vector(num) + j);
	}
}
