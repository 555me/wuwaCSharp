using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckIsInFrequencyManifest : IFlatbufferObject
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

	public EFrequencyManifestMode Mode
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EFrequencyManifestMode.EatFish;
			}
			return (EFrequencyManifestMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICheckIsInFrequencyManifest GetRootAsICheckIsInFrequencyManifest(ByteBuffer _bb)
	{
		return GetRootAsICheckIsInFrequencyManifest(_bb, default);
	}

	public static ICheckIsInFrequencyManifest GetRootAsICheckIsInFrequencyManifest(ByteBuffer _bb, ICheckIsInFrequencyManifest obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckIsInFrequencyManifest __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
