using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowTemplateMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public int CameraId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFlowTemplateMode GetRootAsIFlowTemplateMode(ByteBuffer _bb)
	{
		return GetRootAsIFlowTemplateMode(_bb, default);
	}

	public static IFlowTemplateMode GetRootAsIFlowTemplateMode(ByteBuffer _bb, IFlowTemplateMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowTemplateMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFlowTemplateMode> CreateIFlowTemplateMode(FlatBufferBuilder builder, int Id = 0, int CameraId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCameraId(builder, CameraId);
		AddId(builder, Id);
		return EndIFlowTemplateMode(builder);
	}

	public static void StartIFlowTemplateMode(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddCameraId(FlatBufferBuilder builder, int cameraId)
	{
		builder.AddInt(1, cameraId, 0);
	}

	public static Offset<IFlowTemplateMode> EndIFlowTemplateMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowTemplateMode>(builder.EndTable());
	}

	public IFlowTemplateModeT UnPack()
	{
		IFlowTemplateModeT flowTemplateModeT = new IFlowTemplateModeT();
		UnPackTo(flowTemplateModeT);
		return flowTemplateModeT;
	}

	public void UnPackTo(IFlowTemplateModeT _o)
	{
		_o.Id = Id;
		_o.CameraId = CameraId;
	}

	public static Offset<IFlowTemplateMode> Pack(FlatBufferBuilder builder, IFlowTemplateModeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFlowTemplateMode(builder, _o.Id, _o.CameraId);
	}
}
