using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetCameraAnim : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string CameraAnimDataAsset
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float Speed
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool UseNoise
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetCameraAnim GetRootAsISetCameraAnim(ByteBuffer _bb)
	{
		return GetRootAsISetCameraAnim(_bb, default);
	}

	public static ISetCameraAnim GetRootAsISetCameraAnim(ByteBuffer _bb, ISetCameraAnim obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetCameraAnim __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCameraAnimDataAssetBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetCameraAnimDataAssetArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ISetCameraAnim> CreateISetCameraAnim(FlatBufferBuilder builder, StringOffset CameraAnimDataAssetOffset = default(StringOffset), float Speed = 0f, bool UseNoise = false, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddSpeed(builder, Speed);
		AddCameraAnimDataAsset(builder, CameraAnimDataAssetOffset);
		AddNullMask(builder, NullMask);
		AddUseNoise(builder, UseNoise);
		return EndISetCameraAnim(builder);
	}

	public static void StartISetCameraAnim(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddCameraAnimDataAsset(FlatBufferBuilder builder, StringOffset cameraAnimDataAssetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, cameraAnimDataAssetOffset.Value, 0);
	}

	public static void AddSpeed(FlatBufferBuilder builder, float speed)
	{
		builder.AddFloat(1, speed, 0.0);
	}

	public static void AddUseNoise(FlatBufferBuilder builder, bool useNoise)
	{
		builder.AddBool(2, useNoise, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ISetCameraAnim> EndISetCameraAnim(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetCameraAnim>(builder.EndTable());
	}

	public ISetCameraAnimT UnPack()
	{
		ISetCameraAnimT setCameraAnimT = new ISetCameraAnimT();
		UnPackTo(setCameraAnimT);
		return setCameraAnimT;
	}

	public void UnPackTo(ISetCameraAnimT _o)
	{
		_o.CameraAnimDataAsset = CameraAnimDataAsset;
		_o.Speed = Speed;
		_o.UseNoise = UseNoise;
		_o.NullMask = NullMask;
	}

	public static Offset<ISetCameraAnim> Pack(FlatBufferBuilder builder, ISetCameraAnimT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset cameraAnimDataAssetOffset = ((_o.CameraAnimDataAsset == null) ? default(StringOffset) : builder.CreateString(_o.CameraAnimDataAsset));
		return CreateISetCameraAnim(builder, cameraAnimDataAssetOffset, _o.Speed, _o.UseNoise, _o.NullMask);
	}
}
