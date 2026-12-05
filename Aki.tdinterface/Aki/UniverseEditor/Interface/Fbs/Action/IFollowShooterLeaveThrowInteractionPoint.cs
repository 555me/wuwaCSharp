using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFollowShooterLeaveThrowInteractionPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFollowShooterLeisureInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFollowShooterLeisureInteractType.ResetToPlayer;
			}
			return (EFollowShooterLeisureInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFollowShooterLeaveThrowInteractionPoint GetRootAsIFollowShooterLeaveThrowInteractionPoint(ByteBuffer _bb)
	{
		return GetRootAsIFollowShooterLeaveThrowInteractionPoint(_bb, default);
	}

	public static IFollowShooterLeaveThrowInteractionPoint GetRootAsIFollowShooterLeaveThrowInteractionPoint(ByteBuffer _bb, IFollowShooterLeaveThrowInteractionPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowShooterLeaveThrowInteractionPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFollowShooterLeaveThrowInteractionPoint> CreateIFollowShooterLeaveThrowInteractionPoint(FlatBufferBuilder builder, EFollowShooterLeisureInteractType Type = EFollowShooterLeisureInteractType.ResetToPlayer)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFollowShooterLeaveThrowInteractionPoint(builder);
	}

	public static void StartIFollowShooterLeaveThrowInteractionPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFollowShooterLeisureInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFollowShooterLeaveThrowInteractionPoint> EndIFollowShooterLeaveThrowInteractionPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowShooterLeaveThrowInteractionPoint>(builder.EndTable());
	}

	public IFollowShooterLeaveThrowInteractionPointT UnPack()
	{
		IFollowShooterLeaveThrowInteractionPointT followShooterLeaveThrowInteractionPointT = new IFollowShooterLeaveThrowInteractionPointT();
		UnPackTo(followShooterLeaveThrowInteractionPointT);
		return followShooterLeaveThrowInteractionPointT;
	}

	public void UnPackTo(IFollowShooterLeaveThrowInteractionPointT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFollowShooterLeaveThrowInteractionPoint> Pack(FlatBufferBuilder builder, IFollowShooterLeaveThrowInteractionPointT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFollowShooterLeaveThrowInteractionPoint(builder, _o.Type);
	}
}
