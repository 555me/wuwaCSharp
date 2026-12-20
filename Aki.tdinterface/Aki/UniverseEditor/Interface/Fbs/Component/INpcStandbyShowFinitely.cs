using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcStandbyShowFinitely : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcStandbyShowMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcStandbyShowMode.Finite;
			}
			return (ENpcStandbyShowMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LookAtConfigsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ENpcStandbyShowFinitelyPlayMode PlayMode
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ENpcStandbyShowFinitelyPlayMode.Randomly;
			}
			return (ENpcStandbyShowFinitelyPlayMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MontagesLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static INpcStandbyShowFinitely GetRootAsINpcStandbyShowFinitely(ByteBuffer _bb)
	{
		return GetRootAsINpcStandbyShowFinitely(_bb, default);
	}

	public static INpcStandbyShowFinitely GetRootAsINpcStandbyShowFinitely(ByteBuffer _bb, INpcStandbyShowFinitely obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcStandbyShowFinitely __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public INpcLookAtConfig? LookAtConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(INpcLookAtConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public INpcStandbyShowFinitelyInfo? Montages(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(INpcStandbyShowFinitelyInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
