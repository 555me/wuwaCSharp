using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPhotographCameraTransformAbsolute : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPhotographCameraTransform Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPhotographCameraTransform.Absolute;
			}
			return (EPhotographCameraTransform)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? CameraPos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? CameraRot
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPhotographCameraTransformAbsolute GetRootAsIPhotographCameraTransformAbsolute(ByteBuffer _bb)
	{
		return GetRootAsIPhotographCameraTransformAbsolute(_bb, default);
	}

	public static IPhotographCameraTransformAbsolute GetRootAsIPhotographCameraTransformAbsolute(ByteBuffer _bb, IPhotographCameraTransformAbsolute obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotographCameraTransformAbsolute __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhotographCameraTransformAbsolute> CreateIPhotographCameraTransformAbsolute(FlatBufferBuilder builder, EPhotographCameraTransform Type = EPhotographCameraTransform.Absolute, Offset<IVectorInfo> CameraPosOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> CameraRotOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCameraRot(builder, CameraRotOffset);
		AddCameraPos(builder, CameraPosOffset);
		AddType(builder, Type);
		return EndIPhotographCameraTransformAbsolute(builder);
	}

	public static void StartIPhotographCameraTransformAbsolute(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EPhotographCameraTransform type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCameraPos(FlatBufferBuilder builder, Offset<IVectorInfo> cameraPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, cameraPosOffset.Value, 0);
	}

	public static void AddCameraRot(FlatBufferBuilder builder, Offset<IVectorInfo> cameraRotOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, cameraRotOffset.Value, 0);
	}

	public static Offset<IPhotographCameraTransformAbsolute> EndIPhotographCameraTransformAbsolute(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotographCameraTransformAbsolute>(builder.EndTable());
	}

	public IPhotographCameraTransformAbsoluteT UnPack()
	{
		IPhotographCameraTransformAbsoluteT photographCameraTransformAbsoluteT = new IPhotographCameraTransformAbsoluteT();
		UnPackTo(photographCameraTransformAbsoluteT);
		return photographCameraTransformAbsoluteT;
	}

	public void UnPackTo(IPhotographCameraTransformAbsoluteT _o)
	{
		_o.Type = Type;
		_o.CameraPos = (CameraPos.HasValue ? CameraPos.Value.UnPack() : null);
		_o.CameraRot = (CameraRot.HasValue ? CameraRot.Value.UnPack() : null);
	}

	public static Offset<IPhotographCameraTransformAbsolute> Pack(FlatBufferBuilder builder, IPhotographCameraTransformAbsoluteT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> cameraPosOffset = ((_o.CameraPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.CameraPos));
		Offset<IVectorInfo> cameraRotOffset = ((_o.CameraRot == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.CameraRot));
		return CreateIPhotographCameraTransformAbsolute(builder, _o.Type, cameraPosOffset, cameraRotOffset);
	}
}
