using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExploreSkillArrowInteractPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreSkillInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreSkillInteractType.PullGiant;
			}
			return (EExploreSkillInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float MinDistance
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float InteractWaitTime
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

	public float ShootWaitTime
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExploreSkillArrowInteractPoint GetRootAsIExploreSkillArrowInteractPoint(ByteBuffer _bb)
	{
		return GetRootAsIExploreSkillArrowInteractPoint(_bb, default);
	}

	public static IExploreSkillArrowInteractPoint GetRootAsIExploreSkillArrowInteractPoint(ByteBuffer _bb, IExploreSkillArrowInteractPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreSkillArrowInteractPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IExploreSkillArrowInteractPoint> CreateIExploreSkillArrowInteractPoint(FlatBufferBuilder builder, EExploreSkillInteractType Type = EExploreSkillInteractType.PullGiant, float MinDistance = 0f, float InteractWaitTime = 0f, float ShootWaitTime = 0f)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddShootWaitTime(builder, ShootWaitTime);
		AddInteractWaitTime(builder, InteractWaitTime);
		AddMinDistance(builder, MinDistance);
		AddType(builder, Type);
		return EndIExploreSkillArrowInteractPoint(builder);
	}

	public static void StartIExploreSkillArrowInteractPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EExploreSkillInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMinDistance(FlatBufferBuilder builder, float minDistance)
	{
		builder.AddFloat(1, minDistance, 0.0);
	}

	public static void AddInteractWaitTime(FlatBufferBuilder builder, float interactWaitTime)
	{
		builder.AddFloat(2, interactWaitTime, 0.0);
	}

	public static void AddShootWaitTime(FlatBufferBuilder builder, float shootWaitTime)
	{
		builder.AddFloat(3, shootWaitTime, 0.0);
	}

	public static Offset<IExploreSkillArrowInteractPoint> EndIExploreSkillArrowInteractPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExploreSkillArrowInteractPoint>(builder.EndTable());
	}

	public IExploreSkillArrowInteractPointT UnPack()
	{
		IExploreSkillArrowInteractPointT exploreSkillArrowInteractPointT = new IExploreSkillArrowInteractPointT();
		UnPackTo(exploreSkillArrowInteractPointT);
		return exploreSkillArrowInteractPointT;
	}

	public void UnPackTo(IExploreSkillArrowInteractPointT _o)
	{
		_o.Type = Type;
		_o.MinDistance = MinDistance;
		_o.InteractWaitTime = InteractWaitTime;
		_o.ShootWaitTime = ShootWaitTime;
	}

	public static Offset<IExploreSkillArrowInteractPoint> Pack(FlatBufferBuilder builder, IExploreSkillArrowInteractPointT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIExploreSkillArrowInteractPoint(builder, _o.Type, _o.MinDistance, _o.InteractWaitTime, _o.ShootWaitTime);
	}
}
