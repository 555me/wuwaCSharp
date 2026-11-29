using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckFinishLoading : IFlatbufferObject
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

	public IAllPlayerType? CheckTarget
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IAllPlayerType).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckFinishLoading GetRootAsICheckFinishLoading(ByteBuffer _bb)
	{
		return GetRootAsICheckFinishLoading(_bb, default);
	}

	public static ICheckFinishLoading GetRootAsICheckFinishLoading(ByteBuffer _bb, ICheckFinishLoading obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckFinishLoading __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckFinishLoading> CreateICheckFinishLoading(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, Offset<IAllPlayerType> CheckTargetOffset = default(Offset<IAllPlayerType>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCheckTarget(builder, CheckTargetOffset);
		AddType(builder, Type);
		return EndICheckFinishLoading(builder);
	}

	public static void StartICheckFinishLoading(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCheckTarget(FlatBufferBuilder builder, Offset<IAllPlayerType> checkTargetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, checkTargetOffset.Value, 0);
	}

	public static Offset<ICheckFinishLoading> EndICheckFinishLoading(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckFinishLoading>(builder.EndTable());
	}

	public ICheckFinishLoadingT UnPack()
	{
		ICheckFinishLoadingT checkFinishLoadingT = new ICheckFinishLoadingT();
		UnPackTo(checkFinishLoadingT);
		return checkFinishLoadingT;
	}

	public void UnPackTo(ICheckFinishLoadingT _o)
	{
		_o.Type = Type;
		_o.CheckTarget = (CheckTarget.HasValue ? CheckTarget.Value.UnPack() : null);
	}

	public static Offset<ICheckFinishLoading> Pack(FlatBufferBuilder builder, ICheckFinishLoadingT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IAllPlayerType> checkTargetOffset = ((_o.CheckTarget == null) ? default(Offset<IAllPlayerType>) : IAllPlayerType.Pack(builder, _o.CheckTarget));
		return CreateICheckFinishLoading(builder, _o.Type, checkTargetOffset);
	}
}
