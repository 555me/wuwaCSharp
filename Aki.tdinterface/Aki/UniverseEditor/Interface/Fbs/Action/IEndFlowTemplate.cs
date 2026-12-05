using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEndFlowTemplate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsResetPosition
	{
		get
		{
			int num = __p.__offset(4);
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

	public static IEndFlowTemplate GetRootAsIEndFlowTemplate(ByteBuffer _bb)
	{
		return GetRootAsIEndFlowTemplate(_bb, default);
	}

	public static IEndFlowTemplate GetRootAsIEndFlowTemplate(ByteBuffer _bb, IEndFlowTemplate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEndFlowTemplate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEndFlowTemplate> CreateIEndFlowTemplate(FlatBufferBuilder builder, bool IsResetPosition = false)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddIsResetPosition(builder, IsResetPosition);
		return EndIEndFlowTemplate(builder);
	}

	public static void StartIEndFlowTemplate(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddIsResetPosition(FlatBufferBuilder builder, bool isResetPosition)
	{
		builder.AddBool(0, isResetPosition, false);
	}

	public static Offset<IEndFlowTemplate> EndIEndFlowTemplate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEndFlowTemplate>(builder.EndTable());
	}

	public IEndFlowTemplateT UnPack()
	{
		IEndFlowTemplateT endFlowTemplateT = new IEndFlowTemplateT();
		UnPackTo(endFlowTemplateT);
		return endFlowTemplateT;
	}

	public void UnPackTo(IEndFlowTemplateT _o)
	{
		_o.IsResetPosition = IsResetPosition;
	}

	public static Offset<IEndFlowTemplate> Pack(FlatBufferBuilder builder, IEndFlowTemplateT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEndFlowTemplate(builder, _o.IsResetPosition);
	}
}
