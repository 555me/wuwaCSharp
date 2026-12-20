using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerCanJoinRogue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckPlayerCanJoinActivityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckPlayerCanJoinActivityType.Rogue;
			}
			return (ECheckPlayerCanJoinActivityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool CanJoin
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

	public ERogueThemeType RogueType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ERogueThemeType.ZhongQu;
			}
			return (ERogueThemeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICheckPlayerCanJoinRogue GetRootAsICheckPlayerCanJoinRogue(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerCanJoinRogue(_bb, default);
	}

	public static ICheckPlayerCanJoinRogue GetRootAsICheckPlayerCanJoinRogue(ByteBuffer _bb, ICheckPlayerCanJoinRogue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerCanJoinRogue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
