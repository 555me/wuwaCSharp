using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct ITimeDisplayMaterialParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EParamsPreset Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EParamsPreset.Decal;
			}
			return (EParamsPreset)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTimeDisplayParams TimeDisplayParamsType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTimeDisplayParams.NONE;
			}
			return (TTimeDisplayParams)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ITimeDisplayMaterialParams GetRootAsITimeDisplayMaterialParams(ByteBuffer _bb)
	{
		return GetRootAsITimeDisplayMaterialParams(_bb, default);
	}

	public static ITimeDisplayMaterialParams GetRootAsITimeDisplayMaterialParams(ByteBuffer _bb, ITimeDisplayMaterialParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeDisplayMaterialParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TimeDisplayParams<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITimeDisplayParamsConstant TimeDisplayParamsAsITimeDisplayParamsConstant()
	{
		return this.TimeDisplayParams<ITimeDisplayParamsConstant>().Value;
	}

	public ITimeDisplayParamsVar TimeDisplayParamsAsITimeDisplayParamsVar()
	{
		return this.TimeDisplayParams<ITimeDisplayParamsVar>().Value;
	}
}
