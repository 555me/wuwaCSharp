using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifyAlertValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAlertSystemOption Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAlertSystemOption.EnableAlertArea;
			}
			return (EAlertSystemOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AreaId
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

	public TSetAlertValueType SetTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TSetAlertValueType.NONE;
			}
			return (TSetAlertValueType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TAlertValueChangeSpeed ChangeSpeedType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TAlertValueChangeSpeed.NONE;
			}
			return (TAlertValueChangeSpeed)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IModifyAlertValue GetRootAsIModifyAlertValue(ByteBuffer _bb)
	{
		return GetRootAsIModifyAlertValue(_bb, default);
	}

	public static IModifyAlertValue GetRootAsIModifyAlertValue(ByteBuffer _bb, IModifyAlertValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifyAlertValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? SetType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAddOrSubAlertValue SetTypeAsIAddOrSubAlertValue()
	{
		return this.SetType<IAddOrSubAlertValue>().Value;
	}

	public ICustomAlertValue SetTypeAsICustomAlertValue()
	{
		return this.SetType<ICustomAlertValue>().Value;
	}

	public IMaxAlertValue SetTypeAsIMaxAlertValue()
	{
		return this.SetType<IMaxAlertValue>().Value;
	}

	public IMinAlertValue SetTypeAsIMinAlertValue()
	{
		return this.SetType<IMinAlertValue>().Value;
	}

	public TTable? ChangeSpeed<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAddOrSubAlertValueChangeSpeed ChangeSpeedAsIAddOrSubAlertValueChangeSpeed()
	{
		return this.ChangeSpeed<IAddOrSubAlertValueChangeSpeed>().Value;
	}

	public ICustomAlertValueChangeSpeed ChangeSpeedAsICustomAlertValueChangeSpeed()
	{
		return this.ChangeSpeed<ICustomAlertValueChangeSpeed>().Value;
	}
}
