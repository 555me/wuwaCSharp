using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnterOrbitalCamera : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IEnterOrbitalCameraControlByMove? Option
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IEnterOrbitalCameraControlByMove).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsDisableControlCamera
	{
		get
		{
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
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

	public static IEnterOrbitalCamera GetRootAsIEnterOrbitalCamera(ByteBuffer _bb)
	{
		return GetRootAsIEnterOrbitalCamera(_bb, default);
	}

	public static IEnterOrbitalCamera GetRootAsIEnterOrbitalCamera(ByteBuffer _bb, IEnterOrbitalCamera obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterOrbitalCamera __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnterOrbitalCamera> CreateIEnterOrbitalCamera(FlatBufferBuilder builder, Offset<IEnterOrbitalCameraControlByMove> OptionOffset = default(Offset<IEnterOrbitalCameraControlByMove>), bool IsDisableControlCamera = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddOption(builder, OptionOffset);
		AddNullMask(builder, NullMask);
		AddIsDisableControlCamera(builder, IsDisableControlCamera);
		return EndIEnterOrbitalCamera(builder);
	}

	public static void StartIEnterOrbitalCamera(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddOption(FlatBufferBuilder builder, Offset<IEnterOrbitalCameraControlByMove> optionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, optionOffset.Value, 0);
	}

	public static void AddIsDisableControlCamera(FlatBufferBuilder builder, bool isDisableControlCamera)
	{
		builder.AddBool(1, isDisableControlCamera, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IEnterOrbitalCamera> EndIEnterOrbitalCamera(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnterOrbitalCamera>(builder.EndTable());
	}

	public IEnterOrbitalCameraT UnPack()
	{
		IEnterOrbitalCameraT enterOrbitalCameraT = new IEnterOrbitalCameraT();
		UnPackTo(enterOrbitalCameraT);
		return enterOrbitalCameraT;
	}

	public void UnPackTo(IEnterOrbitalCameraT _o)
	{
		_o.Option = (Option.HasValue ? Option.Value.UnPack() : null);
		_o.IsDisableControlCamera = IsDisableControlCamera;
		_o.NullMask = NullMask;
	}

	public static Offset<IEnterOrbitalCamera> Pack(FlatBufferBuilder builder, IEnterOrbitalCameraT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEnterOrbitalCameraControlByMove> optionOffset = ((_o.Option == null) ? default(Offset<IEnterOrbitalCameraControlByMove>) : IEnterOrbitalCameraControlByMove.Pack(builder, _o.Option));
		return CreateIEnterOrbitalCamera(builder, optionOffset, _o.IsDisableControlCamera, _o.NullMask);
	}
}
