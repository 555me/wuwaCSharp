using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IPhotographCameraCheckType : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPhotographCameraCheckType GetRootAsIPhotographCameraCheckType(ByteBuffer _bb)
	{
		return GetRootAsIPhotographCameraCheckType(_bb, default);
	}

	public static IPhotographCameraCheckType GetRootAsIPhotographCameraCheckType(ByteBuffer _bb, IPhotographCameraCheckType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotographCameraCheckType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhotographCameraCheckType> CreateIPhotographCameraCheckType(FlatBufferBuilder builder, EPhotographCameraCheckType Type = EPhotographCameraCheckType.CameraTemplate)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPhotographCameraCheckType(builder);
	}

	public static void StartIPhotographCameraCheckType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPhotographCameraCheckType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPhotographCameraCheckType> EndIPhotographCameraCheckType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotographCameraCheckType>(builder.EndTable());
	}

	public IPhotographCameraCheckTypeT UnPack()
	{
		IPhotographCameraCheckTypeT photographCameraCheckTypeT = new IPhotographCameraCheckTypeT();
		UnPackTo(photographCameraCheckTypeT);
		return photographCameraCheckTypeT;
	}

	public void UnPackTo(IPhotographCameraCheckTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPhotographCameraCheckType> Pack(FlatBufferBuilder builder, IPhotographCameraCheckTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhotographCameraCheckType(builder, _o.Type);
	}
}
