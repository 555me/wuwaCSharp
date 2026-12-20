using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMonsterNpcInteractTriggerHook : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMonsterNpcInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMonsterNpcInteractType.TriggerHook;
			}
			return (EMonsterNpcInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int HookEntityId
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

	public static IMonsterNpcInteractTriggerHook GetRootAsIMonsterNpcInteractTriggerHook(ByteBuffer _bb)
	{
		return GetRootAsIMonsterNpcInteractTriggerHook(_bb, default);
	}

	public static IMonsterNpcInteractTriggerHook GetRootAsIMonsterNpcInteractTriggerHook(ByteBuffer _bb, IMonsterNpcInteractTriggerHook obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterNpcInteractTriggerHook __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
