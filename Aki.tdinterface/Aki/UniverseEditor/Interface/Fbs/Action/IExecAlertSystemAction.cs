using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExecAlertSystemAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TAlertSystemOption OptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TAlertSystemOption.NONE;
			}
			return (TAlertSystemOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IExecAlertSystemAction GetRootAsIExecAlertSystemAction(ByteBuffer _bb)
	{
		return GetRootAsIExecAlertSystemAction(_bb, default);
	}

	public static IExecAlertSystemAction GetRootAsIExecAlertSystemAction(ByteBuffer _bb, IExecAlertSystemAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExecAlertSystemAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Option<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEnableAlertArea OptionAsIEnableAlertArea()
	{
		return this.Option<IEnableAlertArea>().Value;
	}

	public IEnableAlertUi OptionAsIEnableAlertUi()
	{
		return this.Option<IEnableAlertUi>().Value;
	}

	public IModifyAlertValue OptionAsIModifyAlertValue()
	{
		return this.Option<IModifyAlertValue>().Value;
	}

	public ISetAlertUiVisible OptionAsISetAlertUiVisible()
	{
		return this.Option<ISetAlertUiVisible>().Value;
	}
}
