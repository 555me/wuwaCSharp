using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetAudioEnable : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAudioEnableType SetAudioEnableType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAudioEnableType.Enable;
			}
			return (EAudioEnableType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IRoleSceneVoice? AudioType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IRoleSceneVoice).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetAudioEnable GetRootAsISetAudioEnable(ByteBuffer _bb)
	{
		return GetRootAsISetAudioEnable(_bb, default);
	}

	public static ISetAudioEnable GetRootAsISetAudioEnable(ByteBuffer _bb, ISetAudioEnable obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetAudioEnable __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetAudioEnable> CreateISetAudioEnable(FlatBufferBuilder builder, EAudioEnableType SetAudioEnableType = EAudioEnableType.Enable, Offset<IRoleSceneVoice> AudioTypeOffset = default(Offset<IRoleSceneVoice>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAudioType(builder, AudioTypeOffset);
		AddSetAudioEnableType(builder, SetAudioEnableType);
		return EndISetAudioEnable(builder);
	}

	public static void StartISetAudioEnable(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddSetAudioEnableType(FlatBufferBuilder builder, EAudioEnableType setAudioEnableType)
	{
		builder.AddByte(0, (byte)setAudioEnableType, (byte)0);
	}

	public static void AddAudioType(FlatBufferBuilder builder, Offset<IRoleSceneVoice> audioTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, audioTypeOffset.Value, 0);
	}

	public static Offset<ISetAudioEnable> EndISetAudioEnable(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetAudioEnable>(builder.EndTable());
	}

	public ISetAudioEnableT UnPack()
	{
		ISetAudioEnableT setAudioEnableT = new ISetAudioEnableT();
		UnPackTo(setAudioEnableT);
		return setAudioEnableT;
	}

	public void UnPackTo(ISetAudioEnableT _o)
	{
		_o.SetAudioEnableType = SetAudioEnableType;
		_o.AudioType = (AudioType.HasValue ? AudioType.Value.UnPack() : null);
	}

	public static Offset<ISetAudioEnable> Pack(FlatBufferBuilder builder, ISetAudioEnableT _o)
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
		Offset<IRoleSceneVoice> audioTypeOffset = ((_o.AudioType == null) ? default(Offset<IRoleSceneVoice>) : IRoleSceneVoice.Pack(builder, _o.AudioType));
		return CreateISetAudioEnable(builder, _o.SetAudioEnableType, audioTypeOffset);
	}
}
