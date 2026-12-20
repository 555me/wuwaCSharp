using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDartGameplay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESimpleGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESimpleGameplayType.Cipher;
			}
			return (ESimpleGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MachineEntityId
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

	public TDartInteractType InteractTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TDartInteractType.NONE;
			}
			return (TDartInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IDartGameplay GetRootAsIDartGameplay(ByteBuffer _bb)
	{
		return GetRootAsIDartGameplay(_bb, default);
	}

	public static IDartGameplay GetRootAsIDartGameplay(ByteBuffer _bb, IDartGameplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartGameplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InteractType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDartChampionOwnerInteractType InteractTypeAsIDartChampionOwnerInteractType()
	{
		return this.InteractType<IDartChampionOwnerInteractType>().Value;
	}

	public IDartMachineInteractType InteractTypeAsIDartMachineInteractType()
	{
		return this.InteractType<IDartMachineInteractType>().Value;
	}

	public IDartPlayableRoleInteractType InteractTypeAsIDartPlayableRoleInteractType()
	{
		return this.InteractType<IDartPlayableRoleInteractType>().Value;
	}
}
