using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IEnterLeaveRadius : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EnterRadius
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

	public int LeaveRadius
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnterLeaveRadius GetRootAsIEnterLeaveRadius(ByteBuffer _bb)
	{
		return GetRootAsIEnterLeaveRadius(_bb, default);
	}

	public static IEnterLeaveRadius GetRootAsIEnterLeaveRadius(ByteBuffer _bb, IEnterLeaveRadius obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterLeaveRadius __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnterLeaveRadius> CreateIEnterLeaveRadius(FlatBufferBuilder builder, int EnterRadius = 0, int LeaveRadius = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLeaveRadius(builder, LeaveRadius);
		AddEnterRadius(builder, EnterRadius);
		return EndIEnterLeaveRadius(builder);
	}

	public static void StartIEnterLeaveRadius(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEnterRadius(FlatBufferBuilder builder, int enterRadius)
	{
		builder.AddInt(0, enterRadius, 0);
	}

	public static void AddLeaveRadius(FlatBufferBuilder builder, int leaveRadius)
	{
		builder.AddInt(1, leaveRadius, 0);
	}

	public static Offset<IEnterLeaveRadius> EndIEnterLeaveRadius(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnterLeaveRadius>(builder.EndTable());
	}

	public IEnterLeaveRadiusT UnPack()
	{
		IEnterLeaveRadiusT enterLeaveRadiusT = new IEnterLeaveRadiusT();
		UnPackTo(enterLeaveRadiusT);
		return enterLeaveRadiusT;
	}

	public void UnPackTo(IEnterLeaveRadiusT _o)
	{
		_o.EnterRadius = EnterRadius;
		_o.LeaveRadius = LeaveRadius;
	}

	public static Offset<IEnterLeaveRadius> Pack(FlatBufferBuilder builder, IEnterLeaveRadiusT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnterLeaveRadius(builder, _o.EnterRadius, _o.LeaveRadius);
	}
}
