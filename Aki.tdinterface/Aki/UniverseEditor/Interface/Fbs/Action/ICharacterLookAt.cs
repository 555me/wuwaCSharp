using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICharacterLookAt : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CharEntityId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TCharacterLookAtData TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCharacterLookAtData.NONE;
			}
			return (TCharacterLookAtData)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICharacterLookAt GetRootAsICharacterLookAt(ByteBuffer _bb)
	{
		return GetRootAsICharacterLookAt(_bb, default);
	}

	public static ICharacterLookAt GetRootAsICharacterLookAt(ByteBuffer _bb, ICharacterLookAt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICharacterLookAt __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICharacterLookAtEmptyData TargetAsICharacterLookAtEmptyData()
	{
		return this.Target<ICharacterLookAtEmptyData>().Value;
	}

	public ICharacterLookAtEntityData TargetAsICharacterLookAtEntityData()
	{
		return this.Target<ICharacterLookAtEntityData>().Value;
	}

	public ICharacterLookAtPlayerData TargetAsICharacterLookAtPlayerData()
	{
		return this.Target<ICharacterLookAtPlayerData>().Value;
	}

	public ICharacterLookAtPositionData TargetAsICharacterLookAtPositionData()
	{
		return this.Target<ICharacterLookAtPositionData>().Value;
	}

	public ICharacterLookAtUnlockData TargetAsICharacterLookAtUnlockData()
	{
		return this.Target<ICharacterLookAtUnlockData>().Value;
	}
}
