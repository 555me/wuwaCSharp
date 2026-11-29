using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IPhotoTargetCaptureUiBase : IFlatbufferObject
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

	public static IPhotoTargetCaptureUiBase GetRootAsIPhotoTargetCaptureUiBase(ByteBuffer _bb)
	{
		return GetRootAsIPhotoTargetCaptureUiBase(_bb, default);
	}

	public static IPhotoTargetCaptureUiBase GetRootAsIPhotoTargetCaptureUiBase(ByteBuffer _bb, IPhotoTargetCaptureUiBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotoTargetCaptureUiBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhotoTargetCaptureUiBase> CreateIPhotoTargetCaptureUiBase(FlatBufferBuilder builder, EPhotoTargetCaptureUiType Type = EPhotoTargetCaptureUiType.RequiredPointsCenter)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPhotoTargetCaptureUiBase(builder);
	}

	public static void StartIPhotoTargetCaptureUiBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPhotoTargetCaptureUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPhotoTargetCaptureUiBase> EndIPhotoTargetCaptureUiBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotoTargetCaptureUiBase>(builder.EndTable());
	}

	public IPhotoTargetCaptureUiBaseT UnPack()
	{
		IPhotoTargetCaptureUiBaseT photoTargetCaptureUiBaseT = new IPhotoTargetCaptureUiBaseT();
		UnPackTo(photoTargetCaptureUiBaseT);
		return photoTargetCaptureUiBaseT;
	}

	public void UnPackTo(IPhotoTargetCaptureUiBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPhotoTargetCaptureUiBase> Pack(FlatBufferBuilder builder, IPhotoTargetCaptureUiBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhotoTargetCaptureUiBase(builder, _o.Type);
	}
}
