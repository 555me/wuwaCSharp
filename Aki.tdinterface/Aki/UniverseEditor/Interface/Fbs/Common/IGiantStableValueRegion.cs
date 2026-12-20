using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGiantStableValueRegion : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGiantStableValueType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGiantStableValueType.Region;
			}
			return (EGiantStableValueType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EGiantEcoType EcoType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EGiantEcoType.Fire;
			}
			return (EGiantEcoType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IGiantStableValueRange? Range
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IGiantStableValueRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IGiantStableValueRegion GetRootAsIGiantStableValueRegion(ByteBuffer _bb)
	{
		return GetRootAsIGiantStableValueRegion(_bb, default);
	}

	public static IGiantStableValueRegion GetRootAsIGiantStableValueRegion(ByteBuffer _bb, IGiantStableValueRegion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGiantStableValueRegion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
