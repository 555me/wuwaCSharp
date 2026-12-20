using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneTextGuideUiScaleConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MinDist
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

	public int MaxDist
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

	public float MinScale
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxScale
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

	public ESceneTextGuideUiScaleType ScaleType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return ESceneTextGuideUiScaleType.FarBigNearSmall;
			}
			return (ESceneTextGuideUiScaleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISceneTextGuideUiScaleConfig GetRootAsISceneTextGuideUiScaleConfig(ByteBuffer _bb)
	{
		return GetRootAsISceneTextGuideUiScaleConfig(_bb, default);
	}

	public static ISceneTextGuideUiScaleConfig GetRootAsISceneTextGuideUiScaleConfig(ByteBuffer _bb, ISceneTextGuideUiScaleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneTextGuideUiScaleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
