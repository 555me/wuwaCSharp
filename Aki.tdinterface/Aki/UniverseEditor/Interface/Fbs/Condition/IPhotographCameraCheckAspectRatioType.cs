using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IPhotographCameraCheckAspectRatioType : IFlatbufferObject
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

	public int AspectRatioTypeId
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

	public static IPhotographCameraCheckAspectRatioType GetRootAsIPhotographCameraCheckAspectRatioType(ByteBuffer _bb)
	{
		return GetRootAsIPhotographCameraCheckAspectRatioType(_bb, default);
	}

	public static IPhotographCameraCheckAspectRatioType GetRootAsIPhotographCameraCheckAspectRatioType(ByteBuffer _bb, IPhotographCameraCheckAspectRatioType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotographCameraCheckAspectRatioType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhotographCameraCheckAspectRatioType> CreateIPhotographCameraCheckAspectRatioType(FlatBufferBuilder builder, EPhotographCameraCheckType Type = EPhotographCameraCheckType.CameraTemplate, int AspectRatioTypeId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAspectRatioTypeId(builder, AspectRatioTypeId);
		AddType(builder, Type);
		return EndIPhotographCameraCheckAspectRatioType(builder);
	}

	public static void StartIPhotographCameraCheckAspectRatioType(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPhotographCameraCheckType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAspectRatioTypeId(FlatBufferBuilder builder, int aspectRatioTypeId)
	{
		builder.AddInt(1, aspectRatioTypeId, 0);
	}

	public static Offset<IPhotographCameraCheckAspectRatioType> EndIPhotographCameraCheckAspectRatioType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotographCameraCheckAspectRatioType>(builder.EndTable());
	}

	public IPhotographCameraCheckAspectRatioTypeT UnPack()
	{
		IPhotographCameraCheckAspectRatioTypeT photographCameraCheckAspectRatioTypeT = new IPhotographCameraCheckAspectRatioTypeT();
		UnPackTo(photographCameraCheckAspectRatioTypeT);
		return photographCameraCheckAspectRatioTypeT;
	}

	public void UnPackTo(IPhotographCameraCheckAspectRatioTypeT _o)
	{
		_o.Type = Type;
		_o.AspectRatioTypeId = AspectRatioTypeId;
	}

	public static Offset<IPhotographCameraCheckAspectRatioType> Pack(FlatBufferBuilder builder, IPhotographCameraCheckAspectRatioTypeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhotographCameraCheckAspectRatioType(builder, _o.Type, _o.AspectRatioTypeId);
	}
}
