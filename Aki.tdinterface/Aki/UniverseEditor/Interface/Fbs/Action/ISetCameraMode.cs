using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetCameraMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Mode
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetCameraMode GetRootAsISetCameraMode(ByteBuffer _bb)
	{
		return GetRootAsISetCameraMode(_bb, default);
	}

	public static ISetCameraMode GetRootAsISetCameraMode(ByteBuffer _bb, ISetCameraMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetCameraMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetModeBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetModeArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ISetCameraMode> CreateISetCameraMode(FlatBufferBuilder builder, StringOffset ModeOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddMode(builder, ModeOffset);
		return EndISetCameraMode(builder);
	}

	public static void StartISetCameraMode(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddMode(FlatBufferBuilder builder, StringOffset modeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, modeOffset.Value, 0);
	}

	public static Offset<ISetCameraMode> EndISetCameraMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetCameraMode>(builder.EndTable());
	}

	public ISetCameraModeT UnPack()
	{
		ISetCameraModeT setCameraModeT = new ISetCameraModeT();
		UnPackTo(setCameraModeT);
		return setCameraModeT;
	}

	public void UnPackTo(ISetCameraModeT _o)
	{
		_o.Mode = Mode;
	}

	public static Offset<ISetCameraMode> Pack(FlatBufferBuilder builder, ISetCameraModeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset modeOffset = ((_o.Mode == null) ? default(StringOffset) : builder.CreateString(_o.Mode));
		return CreateISetCameraMode(builder, modeOffset);
	}
}
