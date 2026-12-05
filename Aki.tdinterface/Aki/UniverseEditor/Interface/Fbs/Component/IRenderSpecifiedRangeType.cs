using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRenderSpecifiedRangeType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERenderSpecifiedRangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERenderSpecifiedRangeType.FlowerBridge;
			}
			return (ERenderSpecifiedRangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRenderSpecifiedRangeType GetRootAsIRenderSpecifiedRangeType(ByteBuffer _bb)
	{
		return GetRootAsIRenderSpecifiedRangeType(_bb, default);
	}

	public static IRenderSpecifiedRangeType GetRootAsIRenderSpecifiedRangeType(ByteBuffer _bb, IRenderSpecifiedRangeType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRenderSpecifiedRangeType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRenderSpecifiedRangeType> CreateIRenderSpecifiedRangeType(FlatBufferBuilder builder, ERenderSpecifiedRangeType Type = ERenderSpecifiedRangeType.FlowerBridge)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRenderSpecifiedRangeType(builder);
	}

	public static void StartIRenderSpecifiedRangeType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERenderSpecifiedRangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRenderSpecifiedRangeType> EndIRenderSpecifiedRangeType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRenderSpecifiedRangeType>(builder.EndTable());
	}

	public IRenderSpecifiedRangeTypeT UnPack()
	{
		IRenderSpecifiedRangeTypeT renderSpecifiedRangeTypeT = new IRenderSpecifiedRangeTypeT();
		UnPackTo(renderSpecifiedRangeTypeT);
		return renderSpecifiedRangeTypeT;
	}

	public void UnPackTo(IRenderSpecifiedRangeTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRenderSpecifiedRangeType> Pack(FlatBufferBuilder builder, IRenderSpecifiedRangeTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRenderSpecifiedRangeType(builder, _o.Type);
	}
}
