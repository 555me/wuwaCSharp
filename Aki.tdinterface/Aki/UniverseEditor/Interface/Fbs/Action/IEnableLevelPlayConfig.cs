using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableLevelPlayConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int LevelPlayId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool Enable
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnableLevelPlayConfig GetRootAsIEnableLevelPlayConfig(ByteBuffer _bb)
	{
		return GetRootAsIEnableLevelPlayConfig(_bb, default);
	}

	public static IEnableLevelPlayConfig GetRootAsIEnableLevelPlayConfig(ByteBuffer _bb, IEnableLevelPlayConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableLevelPlayConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnableLevelPlayConfig> CreateIEnableLevelPlayConfig(FlatBufferBuilder builder, int LevelPlayId = 0, bool Enable = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLevelPlayId(builder, LevelPlayId);
		AddEnable(builder, Enable);
		return EndIEnableLevelPlayConfig(builder);
	}

	public static void StartIEnableLevelPlayConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddLevelPlayId(FlatBufferBuilder builder, int levelPlayId)
	{
		builder.AddInt(0, levelPlayId, 0);
	}

	public static void AddEnable(FlatBufferBuilder builder, bool enable)
	{
		builder.AddBool(1, enable, false);
	}

	public static Offset<IEnableLevelPlayConfig> EndIEnableLevelPlayConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableLevelPlayConfig>(builder.EndTable());
	}

	public IEnableLevelPlayConfigT UnPack()
	{
		IEnableLevelPlayConfigT enableLevelPlayConfigT = new IEnableLevelPlayConfigT();
		UnPackTo(enableLevelPlayConfigT);
		return enableLevelPlayConfigT;
	}

	public void UnPackTo(IEnableLevelPlayConfigT _o)
	{
		_o.LevelPlayId = LevelPlayId;
		_o.Enable = Enable;
	}

	public static Offset<IEnableLevelPlayConfig> Pack(FlatBufferBuilder builder, IEnableLevelPlayConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnableLevelPlayConfig(builder, _o.LevelPlayId, _o.Enable);
	}
}
