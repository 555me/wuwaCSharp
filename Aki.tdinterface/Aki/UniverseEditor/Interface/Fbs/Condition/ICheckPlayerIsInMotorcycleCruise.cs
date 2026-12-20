using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerIsInMotorcycleCruise : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsInMotorcycleCruise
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

	public static ICheckPlayerIsInMotorcycleCruise GetRootAsICheckPlayerIsInMotorcycleCruise(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerIsInMotorcycleCruise(_bb, default);
	}

	public static ICheckPlayerIsInMotorcycleCruise GetRootAsICheckPlayerIsInMotorcycleCruise(ByteBuffer _bb, ICheckPlayerIsInMotorcycleCruise obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerIsInMotorcycleCruise __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
