using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonsterCommunicationGroupConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int GroupId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMonsterCommunicationGroupConfig GetRootAsIMonsterCommunicationGroupConfig(ByteBuffer _bb)
	{
		return GetRootAsIMonsterCommunicationGroupConfig(_bb, default);
	}

	public static IMonsterCommunicationGroupConfig GetRootAsIMonsterCommunicationGroupConfig(ByteBuffer _bb, IMonsterCommunicationGroupConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterCommunicationGroupConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMonsterCommunicationGroupConfig> CreateIMonsterCommunicationGroupConfig(FlatBufferBuilder builder, int GroupId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddGroupId(builder, GroupId);
		return EndIMonsterCommunicationGroupConfig(builder);
	}

	public static void StartIMonsterCommunicationGroupConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddGroupId(FlatBufferBuilder builder, int groupId)
	{
		builder.AddInt(0, groupId, 0);
	}

	public static Offset<IMonsterCommunicationGroupConfig> EndIMonsterCommunicationGroupConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterCommunicationGroupConfig>(builder.EndTable());
	}

	public IMonsterCommunicationGroupConfigT UnPack()
	{
		IMonsterCommunicationGroupConfigT monsterCommunicationGroupConfigT = new IMonsterCommunicationGroupConfigT();
		UnPackTo(monsterCommunicationGroupConfigT);
		return monsterCommunicationGroupConfigT;
	}

	public void UnPackTo(IMonsterCommunicationGroupConfigT _o)
	{
		_o.GroupId = GroupId;
	}

	public static Offset<IMonsterCommunicationGroupConfig> Pack(FlatBufferBuilder builder, IMonsterCommunicationGroupConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMonsterCommunicationGroupConfig(builder, _o.GroupId);
	}
}
