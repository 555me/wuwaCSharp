using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetBlendAnim : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPlayerBlendAnimTarget? Target
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayerBlendAnimTarget).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TBlendAnimType BlendTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TBlendAnimType.NONE;
			}
			return (TBlendAnimType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISetBlendAnim GetRootAsISetBlendAnim(ByteBuffer _bb)
	{
		return GetRootAsISetBlendAnim(_bb, default);
	}

	public static ISetBlendAnim GetRootAsISetBlendAnim(ByteBuffer _bb, ISetBlendAnim obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetBlendAnim __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? BlendType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISetAnimSequenceBlendAnimType BlendTypeAsISetAnimSequenceBlendAnimType()
	{
		return this.BlendType<ISetAnimSequenceBlendAnimType>().Value;
	}

	public ISetStateMachineBlendAnimType BlendTypeAsISetStateMachineBlendAnimType()
	{
		return this.BlendType<ISetStateMachineBlendAnimType>().Value;
	}
}
