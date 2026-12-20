using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetHeadIconVisible : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public THeadStyle HeadStyleConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return THeadStyle.NONE;
			}
			return (THeadStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool Visible
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static ISetHeadIconVisible GetRootAsISetHeadIconVisible(ByteBuffer _bb)
	{
		return GetRootAsISetHeadIconVisible(_bb, default);
	}

	public static ISetHeadIconVisible GetRootAsISetHeadIconVisible(ByteBuffer _bb, ISetHeadIconVisible obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetHeadIconVisible __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? HeadStyleConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHeadStyleMonsterDisplay HeadStyleConfigAsIHeadStyleMonsterDisplay()
	{
		return this.HeadStyleConfig<IHeadStyleMonsterDisplay>().Value;
	}

	public IHeadStyleNormal HeadStyleConfigAsIHeadStyleNormal()
	{
		return this.HeadStyleConfig<IHeadStyleNormal>().Value;
	}

	public IHeadStyleVoiceOnly HeadStyleConfigAsIHeadStyleVoiceOnly()
	{
		return this.HeadStyleConfig<IHeadStyleVoiceOnly>().Value;
	}

	public IHeadStyleWarning HeadStyleConfigAsIHeadStyleWarning()
	{
		return this.HeadStyleConfig<IHeadStyleWarning>().Value;
	}

	public IHeadStyleWeakSignal HeadStyleConfigAsIHeadStyleWeakSignal()
	{
		return this.HeadStyleConfig<IHeadStyleWeakSignal>().Value;
	}
}
