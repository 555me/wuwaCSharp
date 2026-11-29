using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IIntervalSplineSpawnAudioConfigBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EIntervalSplineSpawnAudioConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EIntervalSplineSpawnAudioConfigType.AllActorAddAudio;
			}
			return (EIntervalSplineSpawnAudioConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IIntervalSplineSpawnAudioConfigBase GetRootAsIIntervalSplineSpawnAudioConfigBase(ByteBuffer _bb)
	{
		return GetRootAsIIntervalSplineSpawnAudioConfigBase(_bb, default);
	}

	public static IIntervalSplineSpawnAudioConfigBase GetRootAsIIntervalSplineSpawnAudioConfigBase(ByteBuffer _bb, IIntervalSplineSpawnAudioConfigBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IIntervalSplineSpawnAudioConfigBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IIntervalSplineSpawnAudioConfigBase> CreateIIntervalSplineSpawnAudioConfigBase(FlatBufferBuilder builder, EIntervalSplineSpawnAudioConfigType Type = EIntervalSplineSpawnAudioConfigType.AllActorAddAudio)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIIntervalSplineSpawnAudioConfigBase(builder);
	}

	public static void StartIIntervalSplineSpawnAudioConfigBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EIntervalSplineSpawnAudioConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IIntervalSplineSpawnAudioConfigBase> EndIIntervalSplineSpawnAudioConfigBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IIntervalSplineSpawnAudioConfigBase>(builder.EndTable());
	}

	public IIntervalSplineSpawnAudioConfigBaseT UnPack()
	{
		IIntervalSplineSpawnAudioConfigBaseT intervalSplineSpawnAudioConfigBaseT = new IIntervalSplineSpawnAudioConfigBaseT();
		UnPackTo(intervalSplineSpawnAudioConfigBaseT);
		return intervalSplineSpawnAudioConfigBaseT;
	}

	public void UnPackTo(IIntervalSplineSpawnAudioConfigBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IIntervalSplineSpawnAudioConfigBase> Pack(FlatBufferBuilder builder, IIntervalSplineSpawnAudioConfigBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIIntervalSplineSpawnAudioConfigBase(builder, _o.Type);
	}
}
