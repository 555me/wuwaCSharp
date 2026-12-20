using Aki.UniverseEditor.Interface.Fbs.Component;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IComponentFieldModification : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Enable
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

	public EComponent Type
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EComponent.AirWallSpawnerComponent;
			}
			return (EComponent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Field
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Value
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static IComponentFieldModification GetRootAsIComponentFieldModification(ByteBuffer _bb)
	{
		return GetRootAsIComponentFieldModification(_bb, default);
	}

	public static IComponentFieldModification GetRootAsIComponentFieldModification(ByteBuffer _bb, IComponentFieldModification obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IComponentFieldModification __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
