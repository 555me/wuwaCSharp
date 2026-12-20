using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct IFrequencyDetectAiLineConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFrequencyDetectLineOwner Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFrequencyDetectLineOwner.AI;
			}
			return (EFrequencyDetectLineOwner)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Batch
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

	public string LineId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float TrackStayDuration
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float StartDelay
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float PaintSpeed
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static IFrequencyDetectAiLineConfig GetRootAsIFrequencyDetectAiLineConfig(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyDetectAiLineConfig(_bb, default);
	}

	public static IFrequencyDetectAiLineConfig GetRootAsIFrequencyDetectAiLineConfig(ByteBuffer _bb, IFrequencyDetectAiLineConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyDetectAiLineConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
