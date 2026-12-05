using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IPhotoTargetCaptureUiEachRequiredPoints : IFlatbufferObject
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

	public static IPhotoTargetCaptureUiEachRequiredPoints GetRootAsIPhotoTargetCaptureUiEachRequiredPoints(ByteBuffer _bb)
	{
		return GetRootAsIPhotoTargetCaptureUiEachRequiredPoints(_bb, default);
	}

	public static IPhotoTargetCaptureUiEachRequiredPoints GetRootAsIPhotoTargetCaptureUiEachRequiredPoints(ByteBuffer _bb, IPhotoTargetCaptureUiEachRequiredPoints obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotoTargetCaptureUiEachRequiredPoints __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhotoTargetCaptureUiEachRequiredPoints> CreateIPhotoTargetCaptureUiEachRequiredPoints(FlatBufferBuilder builder, EPhotoTargetCaptureUiType Type = EPhotoTargetCaptureUiType.RequiredPointsCenter)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPhotoTargetCaptureUiEachRequiredPoints(builder);
	}

	public static void StartIPhotoTargetCaptureUiEachRequiredPoints(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPhotoTargetCaptureUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPhotoTargetCaptureUiEachRequiredPoints> EndIPhotoTargetCaptureUiEachRequiredPoints(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotoTargetCaptureUiEachRequiredPoints>(builder.EndTable());
	}

	public IPhotoTargetCaptureUiEachRequiredPointsT UnPack()
	{
		IPhotoTargetCaptureUiEachRequiredPointsT photoTargetCaptureUiEachRequiredPointsT = new IPhotoTargetCaptureUiEachRequiredPointsT();
		UnPackTo(photoTargetCaptureUiEachRequiredPointsT);
		return photoTargetCaptureUiEachRequiredPointsT;
	}

	public void UnPackTo(IPhotoTargetCaptureUiEachRequiredPointsT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPhotoTargetCaptureUiEachRequiredPoints> Pack(FlatBufferBuilder builder, IPhotoTargetCaptureUiEachRequiredPointsT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhotoTargetCaptureUiEachRequiredPoints(builder, _o.Type);
	}
}
