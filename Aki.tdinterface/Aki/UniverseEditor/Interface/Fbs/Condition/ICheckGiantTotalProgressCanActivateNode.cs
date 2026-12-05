using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckGiantTotalProgressCanActivateNode : IFlatbufferObject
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

	public bool HasActivateNode
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckGiantTotalProgressCanActivateNode GetRootAsICheckGiantTotalProgressCanActivateNode(ByteBuffer _bb)
	{
		return GetRootAsICheckGiantTotalProgressCanActivateNode(_bb, default);
	}

	public static ICheckGiantTotalProgressCanActivateNode GetRootAsICheckGiantTotalProgressCanActivateNode(ByteBuffer _bb, ICheckGiantTotalProgressCanActivateNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckGiantTotalProgressCanActivateNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckGiantTotalProgressCanActivateNode> CreateICheckGiantTotalProgressCanActivateNode(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, bool HasActivateNode = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddHasActivateNode(builder, HasActivateNode);
		AddType(builder, Type);
		return EndICheckGiantTotalProgressCanActivateNode(builder);
	}

	public static void StartICheckGiantTotalProgressCanActivateNode(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHasActivateNode(FlatBufferBuilder builder, bool hasActivateNode)
	{
		builder.AddBool(1, hasActivateNode, false);
	}

	public static Offset<ICheckGiantTotalProgressCanActivateNode> EndICheckGiantTotalProgressCanActivateNode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckGiantTotalProgressCanActivateNode>(builder.EndTable());
	}

	public ICheckGiantTotalProgressCanActivateNodeT UnPack()
	{
		ICheckGiantTotalProgressCanActivateNodeT checkGiantTotalProgressCanActivateNodeT = new ICheckGiantTotalProgressCanActivateNodeT();
		UnPackTo(checkGiantTotalProgressCanActivateNodeT);
		return checkGiantTotalProgressCanActivateNodeT;
	}

	public void UnPackTo(ICheckGiantTotalProgressCanActivateNodeT _o)
	{
		_o.Type = Type;
		_o.HasActivateNode = HasActivateNode;
	}

	public static Offset<ICheckGiantTotalProgressCanActivateNode> Pack(FlatBufferBuilder builder, ICheckGiantTotalProgressCanActivateNodeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckGiantTotalProgressCanActivateNode(builder, _o.Type, _o.HasActivateNode);
	}
}
