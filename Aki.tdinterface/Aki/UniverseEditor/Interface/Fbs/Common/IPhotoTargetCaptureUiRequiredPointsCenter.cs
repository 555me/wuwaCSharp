using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IPhotoTargetCaptureUiRequiredPointsCenter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPhotoTargetCaptureUiType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPhotoTargetCaptureUiType.RequiredPointsCenter;
			}
			return (EPhotoTargetCaptureUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPhotoTargetCaptureUiRequiredPointsCenter GetRootAsIPhotoTargetCaptureUiRequiredPointsCenter(ByteBuffer _bb)
	{
		return GetRootAsIPhotoTargetCaptureUiRequiredPointsCenter(_bb, default);
	}

	public static IPhotoTargetCaptureUiRequiredPointsCenter GetRootAsIPhotoTargetCaptureUiRequiredPointsCenter(ByteBuffer _bb, IPhotoTargetCaptureUiRequiredPointsCenter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotoTargetCaptureUiRequiredPointsCenter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhotoTargetCaptureUiRequiredPointsCenter> CreateIPhotoTargetCaptureUiRequiredPointsCenter(FlatBufferBuilder builder, EPhotoTargetCaptureUiType Type = EPhotoTargetCaptureUiType.RequiredPointsCenter)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPhotoTargetCaptureUiRequiredPointsCenter(builder);
	}

	public static void StartIPhotoTargetCaptureUiRequiredPointsCenter(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPhotoTargetCaptureUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPhotoTargetCaptureUiRequiredPointsCenter> EndIPhotoTargetCaptureUiRequiredPointsCenter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotoTargetCaptureUiRequiredPointsCenter>(builder.EndTable());
	}

	public IPhotoTargetCaptureUiRequiredPointsCenterT UnPack()
	{
		IPhotoTargetCaptureUiRequiredPointsCenterT photoTargetCaptureUiRequiredPointsCenterT = new IPhotoTargetCaptureUiRequiredPointsCenterT();
		UnPackTo(photoTargetCaptureUiRequiredPointsCenterT);
		return photoTargetCaptureUiRequiredPointsCenterT;
	}

	public void UnPackTo(IPhotoTargetCaptureUiRequiredPointsCenterT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPhotoTargetCaptureUiRequiredPointsCenter> Pack(FlatBufferBuilder builder, IPhotoTargetCaptureUiRequiredPointsCenterT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhotoTargetCaptureUiRequiredPointsCenter(builder, _o.Type);
	}
}
