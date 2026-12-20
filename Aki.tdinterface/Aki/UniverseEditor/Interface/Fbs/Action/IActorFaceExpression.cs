using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorFaceExpression : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActorIndex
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

	public TActorFaceExpression FaceExpressionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TActorFaceExpression.NONE;
			}
			return (TActorFaceExpression)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IActorFaceExpression GetRootAsIActorFaceExpression(ByteBuffer _bb)
	{
		return GetRootAsIActorFaceExpression(_bb, default);
	}

	public static IActorFaceExpression GetRootAsIActorFaceExpression(ByteBuffer _bb, IActorFaceExpression obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorFaceExpression __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? FaceExpression<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorFaceExpressionPlay FaceExpressionAsIActorFaceExpressionPlay()
	{
		return this.FaceExpression<IActorFaceExpressionPlay>().Value;
	}

	public IActorFaceExpressionStop FaceExpressionAsIActorFaceExpressionStop()
	{
		return this.FaceExpression<IActorFaceExpressionStop>().Value;
	}
}
