using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IUnlockGeographicalAtlasV2 : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EUnlockAtlasSystemTypeV2 Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EUnlockAtlasSystemTypeV2.GeographicalAtlas;
			}
			return (EUnlockAtlasSystemTypeV2)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public static IUnlockGeographicalAtlasV2 GetRootAsIUnlockGeographicalAtlasV2(ByteBuffer _bb)
	{
		return GetRootAsIUnlockGeographicalAtlasV2(_bb, default);
	}

	public static IUnlockGeographicalAtlasV2 GetRootAsIUnlockGeographicalAtlasV2(ByteBuffer _bb, IUnlockGeographicalAtlasV2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUnlockGeographicalAtlasV2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
