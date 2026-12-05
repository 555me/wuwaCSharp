using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2TargetCameraDistanceCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MaxDistance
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITakePhoto2TargetCameraDistanceCondition GetRootAsITakePhoto2TargetCameraDistanceCondition(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2TargetCameraDistanceCondition(_bb, default);
	}

	public static ITakePhoto2TargetCameraDistanceCondition GetRootAsITakePhoto2TargetCameraDistanceCondition(ByteBuffer _bb, ITakePhoto2TargetCameraDistanceCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2TargetCameraDistanceCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITakePhoto2TargetCameraDistanceCondition> CreateITakePhoto2TargetCameraDistanceCondition(FlatBufferBuilder builder, int MaxDistance = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddMaxDistance(builder, MaxDistance);
		return EndITakePhoto2TargetCameraDistanceCondition(builder);
	}

	public static void StartITakePhoto2TargetCameraDistanceCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddMaxDistance(FlatBufferBuilder builder, int maxDistance)
	{
		builder.AddInt(0, maxDistance, 0);
	}

	public static Offset<ITakePhoto2TargetCameraDistanceCondition> EndITakePhoto2TargetCameraDistanceCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2TargetCameraDistanceCondition>(builder.EndTable());
	}

	public ITakePhoto2TargetCameraDistanceConditionT UnPack()
	{
		ITakePhoto2TargetCameraDistanceConditionT takePhoto2TargetCameraDistanceConditionT = new ITakePhoto2TargetCameraDistanceConditionT();
		UnPackTo(takePhoto2TargetCameraDistanceConditionT);
		return takePhoto2TargetCameraDistanceConditionT;
	}

	public void UnPackTo(ITakePhoto2TargetCameraDistanceConditionT _o)
	{
		_o.MaxDistance = MaxDistance;
	}

	public static Offset<ITakePhoto2TargetCameraDistanceCondition> Pack(FlatBufferBuilder builder, ITakePhoto2TargetCameraDistanceConditionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITakePhoto2TargetCameraDistanceCondition(builder, _o.MaxDistance);
	}
}
