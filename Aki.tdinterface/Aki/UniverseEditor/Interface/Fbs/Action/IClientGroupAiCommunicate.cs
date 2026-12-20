using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientGroupAiCommunicate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExecClientBattleActionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExecClientBattleActionType.SendTagEventToControlCharacter;
			}
			return (EExecClientBattleActionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int GroupEntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TGroupAiCommunicateOption OptionType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TGroupAiCommunicateOption.NONE;
			}
			return (TGroupAiCommunicateOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IClientGroupAiCommunicate GetRootAsIClientGroupAiCommunicate(ByteBuffer _bb)
	{
		return GetRootAsIClientGroupAiCommunicate(_bb, default);
	}

	public static IClientGroupAiCommunicate GetRootAsIClientGroupAiCommunicate(ByteBuffer _bb, IClientGroupAiCommunicate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientGroupAiCommunicate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Option<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IGroupAiCommunicateAddTag OptionAsIGroupAiCommunicateAddTag()
	{
		return this.Option<IGroupAiCommunicateAddTag>().Value;
	}

	public IGroupAiCommunicateRemoveTag OptionAsIGroupAiCommunicateRemoveTag()
	{
		return this.Option<IGroupAiCommunicateRemoveTag>().Value;
	}
}
