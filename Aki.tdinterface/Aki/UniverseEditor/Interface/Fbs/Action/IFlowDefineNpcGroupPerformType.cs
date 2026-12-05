using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowDefineNpcGroupPerformType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcGroupPerformType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcGroupPerformType.HandInHand;
			}
			return (ENpcGroupPerformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFlowDefineNpcGroupPerformType GetRootAsIFlowDefineNpcGroupPerformType(ByteBuffer _bb)
	{
		return GetRootAsIFlowDefineNpcGroupPerformType(_bb, default);
	}

	public static IFlowDefineNpcGroupPerformType GetRootAsIFlowDefineNpcGroupPerformType(ByteBuffer _bb, IFlowDefineNpcGroupPerformType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowDefineNpcGroupPerformType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFlowDefineNpcGroupPerformType> CreateIFlowDefineNpcGroupPerformType(FlatBufferBuilder builder, ENpcGroupPerformType Type = ENpcGroupPerformType.HandInHand)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFlowDefineNpcGroupPerformType(builder);
	}

	public static void StartIFlowDefineNpcGroupPerformType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcGroupPerformType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFlowDefineNpcGroupPerformType> EndIFlowDefineNpcGroupPerformType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowDefineNpcGroupPerformType>(builder.EndTable());
	}

	public IFlowDefineNpcGroupPerformTypeT UnPack()
	{
		IFlowDefineNpcGroupPerformTypeT flowDefineNpcGroupPerformTypeT = new IFlowDefineNpcGroupPerformTypeT();
		UnPackTo(flowDefineNpcGroupPerformTypeT);
		return flowDefineNpcGroupPerformTypeT;
	}

	public void UnPackTo(IFlowDefineNpcGroupPerformTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFlowDefineNpcGroupPerformType> Pack(FlatBufferBuilder builder, IFlowDefineNpcGroupPerformTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFlowDefineNpcGroupPerformType(builder, _o.Type);
	}
}
