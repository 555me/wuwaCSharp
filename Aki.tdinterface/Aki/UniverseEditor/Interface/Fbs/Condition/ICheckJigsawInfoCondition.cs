using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckJigsawInfoCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TCheckJigsawInfo JigsawConditionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCheckJigsawInfo.NONE;
			}
			return (TCheckJigsawInfo)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckJigsawInfoCondition GetRootAsICheckJigsawInfoCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckJigsawInfoCondition(_bb, default);
	}

	public static ICheckJigsawInfoCondition GetRootAsICheckJigsawInfoCondition(ByteBuffer _bb, ICheckJigsawInfoCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckJigsawInfoCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? JigsawCondition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICheckJigsawItemMove JigsawConditionAsICheckJigsawItemMove()
	{
		return this.JigsawCondition<ICheckJigsawItemMove>().Value;
	}

	public ICheckJigsawItemPlaceIndex JigsawConditionAsICheckJigsawItemPlaceIndex()
	{
		return this.JigsawCondition<ICheckJigsawItemPlaceIndex>().Value;
	}

	public static Offset<ICheckJigsawInfoCondition> CreateICheckJigsawInfoCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, TCheckJigsawInfo JigsawCondition_type = TCheckJigsawInfo.NONE, int JigsawConditionOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddJigsawCondition(builder, JigsawConditionOffset);
		AddJigsawConditionType(builder, JigsawCondition_type);
		AddType(builder, Type);
		return EndICheckJigsawInfoCondition(builder);
	}

	public static void StartICheckJigsawInfoCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddJigsawConditionType(FlatBufferBuilder builder, TCheckJigsawInfo jigsawConditionType)
	{
		builder.AddByte(1, (byte)jigsawConditionType, (byte)0);
	}

	public static void AddJigsawCondition(FlatBufferBuilder builder, int jigsawConditionOffset)
	{
		builder.AddOffset(2, jigsawConditionOffset, 0);
	}

	public static Offset<ICheckJigsawInfoCondition> EndICheckJigsawInfoCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckJigsawInfoCondition>(builder.EndTable());
	}

	public ICheckJigsawInfoConditionT UnPack()
	{
		ICheckJigsawInfoConditionT checkJigsawInfoConditionT = new ICheckJigsawInfoConditionT();
		UnPackTo(checkJigsawInfoConditionT);
		return checkJigsawInfoConditionT;
	}

	public void UnPackTo(ICheckJigsawInfoConditionT _o)
	{
		_o.Type = Type;
		_o.JigsawCondition = new TCheckJigsawInfoUnion();
		_o.JigsawCondition.Type = JigsawConditionType;
		switch (JigsawConditionType)
		{
		case TCheckJigsawInfo.ICheckJigsawItemMove:
			_o.JigsawCondition.Value = (this.JigsawCondition<ICheckJigsawItemMove>().HasValue ? this.JigsawCondition<ICheckJigsawItemMove>().Value.UnPack() : null);
			break;
		case TCheckJigsawInfo.ICheckJigsawItemPlaceIndex:
			_o.JigsawCondition.Value = (this.JigsawCondition<ICheckJigsawItemPlaceIndex>().HasValue ? this.JigsawCondition<ICheckJigsawItemPlaceIndex>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICheckJigsawInfoCondition> Pack(FlatBufferBuilder builder, ICheckJigsawInfoConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TCheckJigsawInfo jigsawCondition_type = ((_o.JigsawCondition != null) ? _o.JigsawCondition.Type : TCheckJigsawInfo.NONE);
		int jigsawConditionOffset = ((_o.JigsawCondition != null) ? TCheckJigsawInfoUnion.Pack(builder, _o.JigsawCondition) : 0);
		return CreateICheckJigsawInfoCondition(builder, _o.Type, jigsawCondition_type, jigsawConditionOffset);
	}
}
