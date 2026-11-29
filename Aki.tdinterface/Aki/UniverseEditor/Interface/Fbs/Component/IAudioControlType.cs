using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAudioControlType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAudioControlType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAudioControlType.Gramophone;
			}
			return (EAudioControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAudioControlType GetRootAsIAudioControlType(ByteBuffer _bb)
	{
		return GetRootAsIAudioControlType(_bb, default);
	}

	public static IAudioControlType GetRootAsIAudioControlType(ByteBuffer _bb, IAudioControlType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAudioControlType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAudioControlType> CreateIAudioControlType(FlatBufferBuilder builder, EAudioControlType Type = EAudioControlType.Gramophone)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAudioControlType(builder);
	}

	public static void StartIAudioControlType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EAudioControlType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAudioControlType> EndIAudioControlType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAudioControlType>(builder.EndTable());
	}

	public IAudioControlTypeT UnPack()
	{
		IAudioControlTypeT audioControlTypeT = new IAudioControlTypeT();
		UnPackTo(audioControlTypeT);
		return audioControlTypeT;
	}

	public void UnPackTo(IAudioControlTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAudioControlType> Pack(FlatBufferBuilder builder, IAudioControlTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAudioControlType(builder, _o.Type);
	}
}
