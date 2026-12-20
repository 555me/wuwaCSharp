using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerEnterClientTriggerDir : IFlatbufferObject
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

	public ECheckEnterClientTriggerTargetType TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECheckEnterClientTriggerTargetType.Player;
			}
			return (ECheckEnterClientTriggerTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DirConfigsTypeLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DirConfigsLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICheckPlayerEnterClientTriggerDir GetRootAsICheckPlayerEnterClientTriggerDir(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerEnterClientTriggerDir(_bb, default);
	}

	public static ICheckPlayerEnterClientTriggerDir GetRootAsICheckPlayerEnterClientTriggerDir(ByteBuffer _bb, ICheckPlayerEnterClientTriggerDir obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerEnterClientTriggerDir __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TCheckEnterTriggerDirType DirConfigsType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TCheckEnterTriggerDirType.NONE;
		}
		return (TCheckEnterTriggerDirType)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? DirConfigs<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
