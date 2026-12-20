using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUnLockCookSystemItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EUnlockSystemItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EUnlockSystemItemType.CookSystem;
			}
			return (EUnlockSystemItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IUnlockCookSystemCookBook? UnlockOption
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IUnlockCookSystemCookBook).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IUnLockCookSystemItem GetRootAsIUnLockCookSystemItem(ByteBuffer _bb)
	{
		return GetRootAsIUnLockCookSystemItem(_bb, default);
	}

	public static IUnLockCookSystemItem GetRootAsIUnLockCookSystemItem(ByteBuffer _bb, IUnLockCookSystemItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUnLockCookSystemItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
