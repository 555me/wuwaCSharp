using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IPreGenderCondtion : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAccessQuestCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAccessQuestCondition.ExploreLevel;
			}
			return (EAccessQuestCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EGender Gender
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EGender.M;
			}
			return (EGender)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IPreGenderCondtion GetRootAsIPreGenderCondtion(ByteBuffer _bb)
	{
		return GetRootAsIPreGenderCondtion(_bb, default);
	}

	public static IPreGenderCondtion GetRootAsIPreGenderCondtion(ByteBuffer _bb, IPreGenderCondtion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPreGenderCondtion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
