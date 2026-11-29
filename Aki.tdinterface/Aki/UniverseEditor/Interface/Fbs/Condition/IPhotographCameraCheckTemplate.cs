using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IPhotographCameraCheckTemplate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPhotographCameraCheckType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPhotographCameraCheckType.CameraTemplate;
			}
			return (EPhotographCameraCheckType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TemplateId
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

	public static IPhotographCameraCheckTemplate GetRootAsIPhotographCameraCheckTemplate(ByteBuffer _bb)
	{
		return GetRootAsIPhotographCameraCheckTemplate(_bb, default);
	}

	public static IPhotographCameraCheckTemplate GetRootAsIPhotographCameraCheckTemplate(ByteBuffer _bb, IPhotographCameraCheckTemplate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotographCameraCheckTemplate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhotographCameraCheckTemplate> CreateIPhotographCameraCheckTemplate(FlatBufferBuilder builder, EPhotographCameraCheckType Type = EPhotographCameraCheckType.CameraTemplate, int TemplateId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTemplateId(builder, TemplateId);
		AddType(builder, Type);
		return EndIPhotographCameraCheckTemplate(builder);
	}

	public static void StartIPhotographCameraCheckTemplate(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPhotographCameraCheckType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTemplateId(FlatBufferBuilder builder, int templateId)
	{
		builder.AddInt(1, templateId, 0);
	}

	public static Offset<IPhotographCameraCheckTemplate> EndIPhotographCameraCheckTemplate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotographCameraCheckTemplate>(builder.EndTable());
	}

	public IPhotographCameraCheckTemplateT UnPack()
	{
		IPhotographCameraCheckTemplateT photographCameraCheckTemplateT = new IPhotographCameraCheckTemplateT();
		UnPackTo(photographCameraCheckTemplateT);
		return photographCameraCheckTemplateT;
	}

	public void UnPackTo(IPhotographCameraCheckTemplateT _o)
	{
		_o.Type = Type;
		_o.TemplateId = TemplateId;
	}

	public static Offset<IPhotographCameraCheckTemplate> Pack(FlatBufferBuilder builder, IPhotographCameraCheckTemplateT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhotographCameraCheckTemplate(builder, _o.Type, _o.TemplateId);
	}
}
