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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<IActorFaceExpression> CreateIActorFaceExpression(FlatBufferBuilder builder, int ActorIndex = 0, TActorFaceExpression FaceExpression_type = TActorFaceExpression.NONE, int FaceExpressionOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFaceExpression(builder, FaceExpressionOffset);
		AddActorIndex(builder, ActorIndex);
		AddFaceExpressionType(builder, FaceExpression_type);
		return EndIActorFaceExpression(builder);
	}

	public static void StartIActorFaceExpression(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddActorIndex(FlatBufferBuilder builder, int actorIndex)
	{
		builder.AddInt(0, actorIndex, 0);
	}

	public static void AddFaceExpressionType(FlatBufferBuilder builder, TActorFaceExpression faceExpressionType)
	{
		builder.AddByte(1, (byte)faceExpressionType, (byte)0);
	}

	public static void AddFaceExpression(FlatBufferBuilder builder, int faceExpressionOffset)
	{
		builder.AddOffset(2, faceExpressionOffset, 0);
	}

	public static Offset<IActorFaceExpression> EndIActorFaceExpression(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorFaceExpression>(builder.EndTable());
	}

	public IActorFaceExpressionT UnPack()
	{
		IActorFaceExpressionT actorFaceExpressionT = new IActorFaceExpressionT();
		UnPackTo(actorFaceExpressionT);
		return actorFaceExpressionT;
	}

	public void UnPackTo(IActorFaceExpressionT _o)
	{
		_o.ActorIndex = ActorIndex;
		_o.FaceExpression = new TActorFaceExpressionUnion();
		_o.FaceExpression.Type = FaceExpressionType;
		switch (FaceExpressionType)
		{
		case TActorFaceExpression.IActorFaceExpressionPlay:
			_o.FaceExpression.Value = (this.FaceExpression<IActorFaceExpressionPlay>().HasValue ? this.FaceExpression<IActorFaceExpressionPlay>().Value.UnPack() : null);
			break;
		case TActorFaceExpression.IActorFaceExpressionStop:
			_o.FaceExpression.Value = (this.FaceExpression<IActorFaceExpressionStop>().HasValue ? this.FaceExpression<IActorFaceExpressionStop>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IActorFaceExpression> Pack(FlatBufferBuilder builder, IActorFaceExpressionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TActorFaceExpression faceExpression_type = ((_o.FaceExpression != null) ? _o.FaceExpression.Type : TActorFaceExpression.NONE);
		int faceExpressionOffset = ((_o.FaceExpression != null) ? TActorFaceExpressionUnion.Pack(builder, _o.FaceExpression) : 0);
		return CreateIActorFaceExpression(builder, _o.ActorIndex, faceExpression_type, faceExpressionOffset);
	}
}
