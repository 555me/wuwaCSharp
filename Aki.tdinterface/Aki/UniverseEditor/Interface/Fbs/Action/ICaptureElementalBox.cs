using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICaptureElementalBox : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TControlElementalBoxType CtrlConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TControlElementalBoxType.NONE;
			}
			return (TControlElementalBoxType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TElementalBoxTargetPosType TargetPosConfigType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TElementalBoxTargetPosType.NONE;
			}
			return (TElementalBoxTargetPosType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float MoveSpeed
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

	public static ICaptureElementalBox GetRootAsICaptureElementalBox(ByteBuffer _bb)
	{
		return GetRootAsICaptureElementalBox(_bb, default);
	}

	public static ICaptureElementalBox GetRootAsICaptureElementalBox(ByteBuffer _bb, ICaptureElementalBox obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICaptureElementalBox __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CtrlConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IControlElementalBoxCapture CtrlConfigAsIControlElementalBoxCapture()
	{
		return this.CtrlConfig<IControlElementalBoxCapture>().Value;
	}

	public IControlElementalBoxReturn CtrlConfigAsIControlElementalBoxReturn()
	{
		return this.CtrlConfig<IControlElementalBoxReturn>().Value;
	}

	public TTable? TargetPosConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IElementalBoxTargetPrefabPos TargetPosConfigAsIElementalBoxTargetPrefabPos()
	{
		return this.TargetPosConfig<IElementalBoxTargetPrefabPos>().Value;
	}

	public IElementalBoxTargetRelativePos TargetPosConfigAsIElementalBoxTargetRelativePos()
	{
		return this.TargetPosConfig<IElementalBoxTargetRelativePos>().Value;
	}
}
