using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IShowcaseFullViewCameraConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Fov
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IPosAndRot? PosAndRot
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPosAndRot).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IShowcaseFullViewCameraConfig GetRootAsIShowcaseFullViewCameraConfig(ByteBuffer _bb)
	{
		return GetRootAsIShowcaseFullViewCameraConfig(_bb, default);
	}

	public static IShowcaseFullViewCameraConfig GetRootAsIShowcaseFullViewCameraConfig(ByteBuffer _bb, IShowcaseFullViewCameraConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowcaseFullViewCameraConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IShowcaseFullViewCameraConfig> CreateIShowcaseFullViewCameraConfig(FlatBufferBuilder builder, float Fov = 0f, Offset<IPosAndRot> PosAndRotOffset = default(Offset<IPosAndRot>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPosAndRot(builder, PosAndRotOffset);
		AddFov(builder, Fov);
		return EndIShowcaseFullViewCameraConfig(builder);
	}

	public static void StartIShowcaseFullViewCameraConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddFov(FlatBufferBuilder builder, float fov)
	{
		builder.AddFloat(0, fov, 0.0);
	}

	public static void AddPosAndRot(FlatBufferBuilder builder, Offset<IPosAndRot> posAndRotOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, posAndRotOffset.Value, 0);
	}

	public static Offset<IShowcaseFullViewCameraConfig> EndIShowcaseFullViewCameraConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowcaseFullViewCameraConfig>(builder.EndTable());
	}

	public IShowcaseFullViewCameraConfigT UnPack()
	{
		IShowcaseFullViewCameraConfigT showcaseFullViewCameraConfigT = new IShowcaseFullViewCameraConfigT();
		UnPackTo(showcaseFullViewCameraConfigT);
		return showcaseFullViewCameraConfigT;
	}

	public void UnPackTo(IShowcaseFullViewCameraConfigT _o)
	{
		_o.Fov = Fov;
		_o.PosAndRot = (PosAndRot.HasValue ? PosAndRot.Value.UnPack() : null);
	}

	public static Offset<IShowcaseFullViewCameraConfig> Pack(FlatBufferBuilder builder, IShowcaseFullViewCameraConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPosAndRot> posAndRotOffset = ((_o.PosAndRot == null) ? default(Offset<IPosAndRot>) : IPosAndRot.Pack(builder, _o.PosAndRot));
		return CreateIShowcaseFullViewCameraConfig(builder, _o.Fov, posAndRotOffset);
	}
}
