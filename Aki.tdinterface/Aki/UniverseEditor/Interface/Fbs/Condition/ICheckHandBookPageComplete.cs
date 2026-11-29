using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckHandBookPageComplete : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckSystemStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckSystemStateType.TrackMoonBuilding;
			}
			return (ECheckSystemStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public bool IsComplete
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckHandBookPageComplete GetRootAsICheckHandBookPageComplete(ByteBuffer _bb)
	{
		return GetRootAsICheckHandBookPageComplete(_bb, default);
	}

	public static ICheckHandBookPageComplete GetRootAsICheckHandBookPageComplete(ByteBuffer _bb, ICheckHandBookPageComplete obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckHandBookPageComplete __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckHandBookPageComplete> CreateICheckHandBookPageComplete(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding, int Id = 0, bool IsComplete = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddId(builder, Id);
		AddIsComplete(builder, IsComplete);
		AddType(builder, Type);
		return EndICheckHandBookPageComplete(builder);
	}

	public static void StartICheckHandBookPageComplete(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddIsComplete(FlatBufferBuilder builder, bool isComplete)
	{
		builder.AddBool(2, isComplete, false);
	}

	public static Offset<ICheckHandBookPageComplete> EndICheckHandBookPageComplete(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckHandBookPageComplete>(builder.EndTable());
	}

	public ICheckHandBookPageCompleteT UnPack()
	{
		ICheckHandBookPageCompleteT checkHandBookPageCompleteT = new ICheckHandBookPageCompleteT();
		UnPackTo(checkHandBookPageCompleteT);
		return checkHandBookPageCompleteT;
	}

	public void UnPackTo(ICheckHandBookPageCompleteT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.IsComplete = IsComplete;
	}

	public static Offset<ICheckHandBookPageComplete> Pack(FlatBufferBuilder builder, ICheckHandBookPageCompleteT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckHandBookPageComplete(builder, _o.Type, _o.Id, _o.IsComplete);
	}
}
