using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IResetPlayerCameraFocus : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TResetPlayerFocusType ResetTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TResetPlayerFocusType.NONE;
			}
			return (TResetPlayerFocusType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float FadeInTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool CannotInterrupt
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float Duration
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IResetPlayerCameraFocus GetRootAsIResetPlayerCameraFocus(ByteBuffer _bb)
	{
		return GetRootAsIResetPlayerCameraFocus(_bb, default);
	}

	public static IResetPlayerCameraFocus GetRootAsIResetPlayerCameraFocus(ByteBuffer _bb, IResetPlayerCameraFocus obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResetPlayerCameraFocus __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ResetType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IResetPlayerFocusToDefaultDirection ResetTypeAsIResetPlayerFocusToDefaultDirection()
	{
		return this.ResetType<IResetPlayerFocusToDefaultDirection>().Value;
	}

	public IResetPlayerFocusToFixedDirection ResetTypeAsIResetPlayerFocusToFixedDirection()
	{
		return this.ResetType<IResetPlayerFocusToFixedDirection>().Value;
	}
}
