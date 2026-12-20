using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorLookAtPositionData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EActorLookAtMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EActorLookAtMode.Talker;
			}
			return (EActorLookAtMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool Lock
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IVectorInfo? Pos
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IActorLookAtPositionData GetRootAsIActorLookAtPositionData(ByteBuffer _bb)
	{
		return GetRootAsIActorLookAtPositionData(_bb, default);
	}

	public static IActorLookAtPositionData GetRootAsIActorLookAtPositionData(ByteBuffer _bb, IActorLookAtPositionData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorLookAtPositionData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
